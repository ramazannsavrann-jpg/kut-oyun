# Sınama betiklerinin ortak parçası: oyunu başlatır, kare alır
import sys,os; sys.path.insert(0,os.path.dirname(os.path.abspath(__file__))); os.environ.setdefault("CHROME","/usr/bin/google-chrome")
CIK=os.environ.get("CIKTI","/tmp/g"); os.makedirs(CIK,exist_ok=True)
from oyna import *
def basla(pg,cls=None):
    if cls: pg.evaluate("c=>{document.querySelector(`[data-c=\"${c}\"]`)?.click()}",cls)
    pg.fill('#ad','Rmzn'); pg.click('#basla'); pg.evaluate("()=>{for(let i=0;i<150;i++)kut.logic(.033)}")
def kare(pg,ad,js='',n=40):
    pg.evaluate("([js,n])=>{eval(js);for(let i=0;i<n;i++){kut.logic(.02);kut.draw(.02)}}",[js,n]); pg.screenshot(path=f'{CIK}/{ad}.png')
