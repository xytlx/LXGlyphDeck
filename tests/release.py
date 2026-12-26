"""Read-only archive and distribution audit for the local 0.2.0 deliverables."""
from pathlib import Path,PurePosixPath
import hashlib,zipfile,stat,sys,subprocess
base=Path(__file__).resolve().parents[1]
dist=Path(sys.argv[1])
desktop={'LXGlyphDeck.exe','LICENSE','QuickStart.txt'}
user='LXGlyphDeck-Windows-x64.zip'
source='LXGlyphDeck-Source.zip'
def audit(z):
    seen=set()
    for i in z.infolist():
        name=i.filename
        p=PurePosixPath(name)
        assert not p.is_absolute() and '..' not in p.parts and '\\' not in name and ':' not in name
        assert not stat.S_ISLNK(i.external_attr>>16)
        assert name.casefold() not in seen
        assert not any(part in ('.qa','.git','bin','CF-Trial','node_modules','__pycache__') for part in p.parts)
        seen.add(name.casefold())
    assert z.testzip() is None
assert dist.is_dir(), 'release directory missing'
assert set(f.name for f in dist.iterdir())==desktop|{user,source,'SHA256SUMS.txt'}
checks={}
for line in (dist/'SHA256SUMS.txt').read_text(encoding='utf8').splitlines():
    h,n=line.split('  ')
    assert n not in checks and n in desktop|{user,source}
    checks[n]=h.lower()
    assert hashlib.sha256((dist/n).read_bytes()).hexdigest()==checks[n]
assert set(checks)==desktop|{user,source}
with zipfile.ZipFile(dist/user) as z:
    audit(z)
    assert set(z.namelist())==desktop
    for n in desktop: assert z.read(n)==(dist/n).read_bytes()
with zipfile.ZipFile(dist/source) as z:
    audit(z)
    names={i.filename for i in z.infolist() if not i.is_dir()}
    tracked=set(subprocess.check_output(['git','ls-files','-z'],cwd=base).decode().strip('\0').split('\0'))
    prefix="LXGlyphDeck-0.2.0/" if "LXGlyphDeck-0.2.0/LICENSE" in names else ""
    assert {k.removeprefix(prefix) for k in names}==tracked
    for n in names:
        assert not n.lower().endswith(('.zip','.exe','.dll','.log','.pdb'))
        data=z.read(n)
        assert b'C:\\Users\\' not in data and b'D:\\Desktop\\' not in data
        head=subprocess.check_output(['git','show','HEAD:'+n.removeprefix(prefix)],cwd=base)
        if n.endswith(('.ps1','.txt')):
            data=data.replace(b'\r\n',b'\n')
            head=head.replace(b'\r\n',b'\n')
        assert data==head, n
assert (base/'bin/LXGlyphDeck.exe').read_bytes()==(dist/'LXGlyphDeck.exe').read_bytes()
print('OK - desktop files, checksums, archives and HEAD source match')
