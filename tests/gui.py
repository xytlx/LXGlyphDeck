"""Launch our UI Automation runner on a unique, non-interactive desktop."""
import sys, os, subprocess
from pathlib import Path
from desktop import spawn,k,w
app=Path(sys.argv[1]).resolve()
zipfile=Path(sys.argv[2]).resolve() if len(sys.argv)==3 and sys.argv[2]!='--preview-only' else '--preview-only'
assert '.qa' in app.parts and app.name=='LXGlyphDeck.exe' and app.exists()
assert not (app.parent/'CF-Trial').exists() and not (app.parent/'gui.log').exists()
fx=Path(os.environ['WINDIR'])/'Microsoft.NET/Framework64/v4.0.30319'
test=app.parent/'Gui.exe'
subprocess.run([str(fx/'csc.exe'),'/nologo','/codepage:65001','/out:'+str(test),
    *['/r:'+str(fx/'WPF'/(n+'.dll')) for n in ('WindowsBase','UIAutomationClient','UIAutomationTypes')],
    str(Path(__file__).with_name('Gui.cs'))],check=True)
for var in ('APPDATA','LOCALAPPDATA','USERPROFILE','TEMP','TMP'):
    p=app.parent/'profile'/var
    p.mkdir(parents=True)
    os.environ[var]=str(p)
pi=spawn(test,subprocess.list2cmdline([str(app),str(zipfile)]))
print("private GUI test",pi.pid,flush=True)
if k.WaitForSingleObject(w.HANDLE(pi.process),400000)!=0: raise RuntimeError('timeout')
s=(app.parent/'gui.log').read_text(encoding="utf-8")
print(s)
assert s.endswith('PASS GUI\n')
