using System;
using System.IO;
using System.IO.Compression;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Security.Cryptography;
using System.Text;

namespace XytlxGlyphDeck {
    public sealed class Trial {
        public const string Download = "https://update.code.visualstudio.com/1.151.1/win32-x64-archive/stable";
        const string ZipHash = "4e6ab3d7468ea9c0aeb743c81a38af44031605be9e410f62d6f830ed5e46d75a";
        const string PathsHash = "97bad1c7e5b5650264a01bb9c625bfcbb11e8204310493d9f7c9787f20fbb18f";
        const string TreeHash = "bfa13295dbf44c55ed0e5a81c4fddfdaac7e66f03ecc354354c157cbd98443b6";
        const string CssHash = "984c6b6005baed957f0e588a76c3f6e3eee9c98cf8460e021bf6342755ea5ef6";
        const int CssLength = 2446050;
        const string Css = "5333c1dd67/resources/app/out/vs/workbench/workbench.desktop.main.css";
        const string Marker = "CodeFont.local";
        const string MarkerText = "CodeFont/1 " + ZipHash;
        const string Wrong = "仅支持原版 VS Code 1.151.1 Windows x64 ZIP。请从「使用说明」获取，直接选 ZIP 或全新解压的 Code.exe。";
        const string Changed = "程序文件与原版不符，可能已更新或被改动。已停止，请用原版 ZIP 在新文件夹重建。";
        const string Unsafe = "路径含链接、网络位置或异常目录。请把程序和 ZIP 放在普通的本地文件夹。";
        public string Home {get; private set;}
        public string Editor {get {return Path.Combine(Home,"Code");}}
        public bool Exists {get {return Directory.Exists(Home) || File.Exists(Home);}}
        public Action<string> Progress = delegate {};
        public Trial(string path) { Home=Path.Combine(Path.GetFullPath(path),"CF-Trial"); }

        static void Require(bool ok,string message) {
            if(!ok) throw new InvalidDataException(message);
        }
        static void Plain(string path) {
            Require((File.GetAttributes(path) & FileAttributes.ReparsePoint)==0, Unsafe);
        }
        static void Local(string path) {
            string full=Path.GetFullPath(path);
            Require(!full.StartsWith(@"\\") && new DriveInfo(Path.GetPathRoot(full)).DriveType == DriveType.Fixed,Unsafe);
            for(string p=full; p!=null; p=Path.GetDirectoryName(p)) Plain(p);
        }

        static string Hex(byte[] bytes) { return BitConverter.ToString(bytes).Replace("-","").ToLowerInvariant(); }
        static string Digest(string text) {
            using (var h=new SHA256CryptoServiceProvider()) return Hex(h.ComputeHash(Encoding.UTF8.GetBytes(text)));
        }
        static string Digest(Stream stream) {
            using (var h=new SHA256CryptoServiceProvider()) return Hex(h.ComputeHash(stream));
        }

        // Reject links before descending. Only the trial's top-level portable data is mutable.
        static void Walk(string root, string sub, List<string> files, bool portable) {
            Require(sub.Length<240,Unsafe);
            foreach(var p in Directory.EnumerateFileSystemEntries(Path.Combine(root,sub))) {
                Plain(p);
                string rel=sub+Path.GetFileName(p);
                if(portable && rel=="data") continue;
                if(Directory.Exists(p)) Walk(root, rel+"/",files,portable);
                else {
                    files.Add(rel);
                    Require(files.Count<=3448,Wrong);
                }
            }
        }
        static List<string> Inventory(string root, bool portable) {
            Local(root);
            if(!portable) Require(!Directory.Exists(Path.Combine(root,"data")) && File.Exists(Path.Combine(root,Css)),Wrong);
            var files=new List<string>();
            Walk(root,"",files,portable);
            files.Sort(StringComparer.Ordinal);
            Require(Digest(string.Join("\n",files)+"\n")==PathsHash, portable? Changed:Wrong);
            return files;
        }

        // The original byte prefix is the recovery source. Reconstruct and compare the
        // entire generated suffix so that foreign edits cannot be silently discarded.
        static StyleChoice Inspect(string file,out byte[] original) {
            long length=new FileInfo(file).Length;
            Require(length>=CssLength && length<=CssLength+4096,Changed);
            byte[] bytes=File.ReadAllBytes(file);
            Require(bytes.Length>=CssLength,Changed);
            using(var h=new SHA256CryptoServiceProvider()) Require(Hex(h.ComputeHash(bytes,0,CssLength))==CssHash,Changed);
            var state=StyleChoice.Parse(bytes,CssLength);
            Array.Resize(ref bytes,CssLength);
            original=bytes;
            return state;
        }

        static void Verify(string root, bool portable) {
            var entries=Inventory(root,portable);
            var list=new StringBuilder();
            foreach(string path in entries) {
                string file=Path.Combine(root,path);
                string hash;
                if(path==Css && portable) {
                    byte[] original;
                    Inspect(file,out original);
                    hash=CssHash;
                } else using(var s=File.OpenRead(file)) hash=Digest(s);
                list.Append(path).Append('\t').Append(hash).Append('\n');
            }
            Require(Digest(list.ToString())==TreeHash,Changed);
        }

        void Owned() {
            string flag=Path.Combine(Home,Marker);
            Require(File.Exists(flag) && Directory.Exists(Editor),"找不到完整的试用副本。请将 XytlxGlyphDeck.exe 放在新文件夹中重建。");
            Local(flag);
            Require(new FileInfo(flag).Length<256 && File.ReadAllText(flag)==MarkerText,Changed);
            foreach(string path in new[]{"data","data/user-data","data/extensions","data/tmp"}) {
                string full=Path.Combine(Editor,path);
                Require(Directory.Exists(full),"便携数据目录缺失，已停止。请用原版 ZIP 新建副本。");
                Local(full);
            }
        }
        public StyleChoice Read() {
            Owned();
            var css=Path.Combine(Editor,Css);
            Local(css);
            byte[] original;
            return Inspect(css,out original);
        }

        static void ReplaceStyle(string root, StyleChoice next) {
            string file=Path.Combine(root,Css);
            Local(file);
            byte[] original;
            Inspect(file,out original);
            string temp=file+"."+Guid.NewGuid().ToString("N").Substring(0,10);
            using(var output=new FileStream(temp,FileMode.CreateNew,FileAccess.Write,FileShare.None)) {
                output.Write(original,0,original.Length);
                if(next!=null) {
                    byte[] data=Encoding.UTF8.GetBytes(next.Suffix());
                    output.Write(data,0,data.Length);
                }
                output.Flush(true);
            }
            try {
                byte[] check;
                Inspect(temp,out check);
                File.Replace(temp,file,null);
            } finally { if(File.Exists(temp)) File.Delete(temp); }
        }
        public void Create(string source,string family,int pixels) {
            var style=new StyleChoice(family,pixels);
            Require(!Exists,"已有 CF-Trial 文件夹，不能覆盖。请重新打开 XytlxGlyphDeck，或放到新文件夹再试。");
            string parent=Path.GetDirectoryName(Home);
            Local(parent);
            source=Path.GetFullPath(source);
            Local(source);
            bool zip=Path.GetExtension(source).Equals(".zip",StringComparison.OrdinalIgnoreCase);
            string original=Path.GetDirectoryName(source);
            Require(zip || Path.GetFileName(source).Equals("Code.exe",StringComparison.OrdinalIgnoreCase),Wrong);
            Require(zip || !(Home+"\\").StartsWith(original+"\\",StringComparison.OrdinalIgnoreCase),Wrong);
            Require(new DriveInfo(Path.GetPathRoot(Home)).AvailableFreeSpace>1500000000L,"磁盘空间不足，请至少留出 1.5 GB。");
            string stage=Path.Combine(parent,"cf-"+Guid.NewGuid().ToString("N").Substring(0,10));
            string root=Path.Combine(stage,"Code");
            Require(!Directory.Exists(stage),Unsafe);
            Progress("正在核对官方版本和文件指纹…");
            if(zip) {
                using(var fs=File.OpenRead(source)) {
                    Require(fs.Length==364487471 && Digest(fs)==ZipHash,Wrong);
                    fs.Position=0;
                    Progress("正在解压独立副本，原 ZIP 保持不变…");
                    // Only the pinned Microsoft bytes from this same, write-locked handle.
                    using(var archive=new ZipArchive(fs,ZipArchiveMode.Read)) archive.ExtractToDirectory(root);
                }
            } else {
                var entries=Inventory(original,false);
                Verify(original,false);
                Progress("正在复制全新解压版…");
                foreach(string relative in entries) {
                    string to=Path.Combine(root,relative);
                    Directory.CreateDirectory(Path.GetDirectoryName(to));
                    File.Copy(Path.Combine(original,relative),to,false);
                }
            }
            Progress("正在核对副本的 3,448 个文件…");
            Verify(root,false);
            foreach(string dir in new[]{"user-data","extensions","tmp"})
                Directory.CreateDirectory(Path.Combine(root,"data",dir));
            ReplaceStyle(root,style);
            using(var w=new StreamWriter(new FileStream(Path.Combine(stage,Marker),FileMode.CreateNew))) w.Write(MarkerText);
            // A transient reader inside the directory can prevent its final rename
            // on Windows. Never reuse an existing destination or change permissions.
            for (int retry=0; ; retry++) {
                try { Directory.Move(stage,Home); break; }
                catch (Exception error) {
                    if (!(error is UnauthorizedAccessException) && !(error is IOException && error.HResult==unchecked((int)0x80070005))) throw;
                    if (retry>=10 || Exists || !Directory.Exists(stage)) throw;
                    System.Threading.Thread.Sleep(350);
                }
            }
        }

        void Ready() {
            Owned();
            string exe=Path.Combine(Editor,"Code.exe");
            Local(exe);
            const string close="请保存并关闭试用副本的窗口，等几秒再试。日常 VS Code 无需关闭。";
            foreach(var process in Process.GetProcessesByName("Code")) using(process) {
                try {
                    // A process may already have exited between enumeration and inspection.
                    var module=process.MainModule;
                    if(module!=null) Require(!string.Equals(module.FileName,exe,StringComparison.OrdinalIgnoreCase),close);
                } catch(InvalidOperationException) { }
                  catch(System.ComponentModel.Win32Exception) { }
            }
            try { using(File.Open(exe,FileMode.Open,FileAccess.Read,FileShare.None)) {} }
            catch(IOException) {throw new InvalidDataException(close);}
            Progress("正在核对副本的 3,448 个文件…");
            Verify(Editor,true);
        }
        public void Apply(string family,int pixels) {
            var style=new StyleChoice(family,pixels);
            Ready();
            ReplaceStyle(Editor,style);
        }
        public void Restore() { Ready(); ReplaceStyle(Editor,null); }
        static void CheckData(string dir) {
            foreach(var entry in Directory.EnumerateFileSystemEntries(dir)) {
                Plain(entry);
                if(Directory.Exists(entry)) CheckData(entry);
            }
        }
        public ProcessStartInfo LaunchInfo() {
            Ready();
            string data=Path.Combine(Editor,"data");
            CheckData(data);
            var info=new ProcessStartInfo(Path.Combine(Editor,"Code.exe"),
                "--new-window --user-data-dir \""+Path.Combine(data,"user-data")+"\" --extensions-dir \""+Path.Combine(data,"extensions")+"\"") {
                WorkingDirectory=Editor, UseShellExecute=false
            };
            foreach(string k in new[]{"VSCODE_IPC_HOOK_CLI","ELECTRON_RUN_AS_NODE","VSCODE_DEV","VSCODE_CWD","VSCODE_APPDATA"})
                info.EnvironmentVariables.Remove(k);
            info.EnvironmentVariables["VSCODE_PORTABLE"]=data;
            return info;
        }
    }
}
