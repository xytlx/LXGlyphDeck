"""Run only our test fixtures on a private Windows desktop, never switch to it."""
import sys, ctypes as c, subprocess, uuid, os
from ctypes import wintypes as w
from pathlib import Path
u,k=c.WinDLL("user32",use_last_error=True),c.WinDLL("kernel32",use_last_error=True)
class Start(c.Structure):
    _fields_=[('cb',w.DWORD),('reserved',w.LPWSTR),('desktop',w.LPWSTR),('title',w.LPWSTR),
        ('geometry',w.DWORD*7),('flags',w.DWORD),('show',w.WORD),('cb2',w.WORD),
        ('reserved2',c.c_void_p),('streams',w.HANDLE*3)]
class Info(c.Structure):
    _fields_=[('process',w.HANDLE),('thread',w.HANDLE),('pid',w.DWORD),('tid',w.DWORD)]
u.CreateDesktopW.restype=w.HANDLE
u.CreateDesktopW.argtypes=[w.LPCWSTR,c.c_void_p,c.c_void_p,w.DWORD,w.DWORD,c.c_void_p]
def spawn(path,arguments):
    desktop='XytlxGlyphDeckTest'+uuid.uuid4().hex
    h=u.CreateDesktopW(desktop,None,None,0,0x1ff,None)
    if not h: raise c.WinError(c.get_last_error())
    si=Start()
    si.cb=c.sizeof(si)
    si.desktop=desktop
    si.flags=1
    si.show=0
    pi=Info()
    cmd=c.create_unicode_buffer('"'+str(path)+'" '+arguments)
    if not k.CreateProcessW(str(path),cmd,None,None,False,0,None,str(path.parent),c.byref(si),c.byref(pi)):
        raise c.WinError(c.get_last_error())
    return pi
if __name__=='__main__':
    exe=Path(sys.argv[1]).resolve()
    if '.qa' not in exe.parts or exe.name!='Code.exe' or exe.parent.parent.name!='CF-Trial':
        raise ValueError("requires a new QA trial")
    root=exe.parent.parent.parent
    sample=root/'Sample'
    sample.mkdir(exist_ok=True)
    text=sample/'demo.txt'
    text.write_text('XytlxGlyphDeck sample\n',encoding='utf8')
    for var in ('APPDATA','LOCALAPPDATA','USERPROFILE','TEMP','TMP'):
        p=root/'test-profile'/var
        p.mkdir(parents=True,exist_ok=True)
        os.environ[var]=str(p)
    os.environ['VSCODE_PORTABLE']=str(exe.parent/'data')
    for var in ('VSCODE_IPC_HOOK_CLI','ELECTRON_RUN_AS_NODE','VSCODE_APPDATA','VSCODE_CWD','VSCODE_DEV'):
        os.environ.pop(var,None)
    args=sys.argv[2]+' '+subprocess.list2cmdline(['--remote-debugging-port='+str(int(sys.argv[3])),str(sample),str(text)])
    pi=spawn(exe,args)
    print('QA pid',pi.pid,flush=True)
    try:
        subprocess.run(['node',str(Path(__file__).with_name('measure.cjs')),sys.argv[3],str(root),sys.argv[4],sys.argv[5]],check=True,timeout=75)
    finally:
        if k.WaitForSingleObject(w.HANDLE(pi.process),12000)==258:
            print('Test process did not exit, closing only this QA process')
            k.TerminateProcess(w.HANDLE(pi.process),1)
