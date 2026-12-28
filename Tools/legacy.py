"""Rehydrate the retired package and its isolated QA fixture outside Assets."""
import io
import shutil
import subprocess
import sys
import tempfile
import zipfile
from pathlib import Path

BASE = '2db1afbcdf8e866a8701f1bd7118d721bd4b3906'
ROOT = Path(__file__).resolve().parents[1]


def stage(code):
    if code not in ('B05','B17'):
        raise ValueError(code)
    paths = [f'Assets/{code}/Prefabs', f'Assets/{code}/Prefabs.meta',
             f'Assets/FactoryTests/{code}', f'Assets/FactoryTests/{code}.meta']
    try:
        data = subprocess.check_output(['git','archive','--format=zip',BASE,'--',*paths],cwd=ROOT)
    except subprocess.CalledProcessError:
        raise SystemExit('Export storico: serve la cronologia della Factory fino a '+BASE)
    (ROOT/'Temp').mkdir(exist_ok=True)
    dest = Path(tempfile.mkdtemp(prefix=code+'-legacy-',dir=ROOT/'Temp'))
    try:
        with zipfile.ZipFile(io.BytesIO(data)) as archive:
            archive.extractall(dest)
        shutil.copytree(ROOT/'Assets'/code,dest/'Assets'/code,dirs_exist_ok=True)
        shutil.copyfile(ROOT/f'Assets/{code}.meta',dest/f'Assets/{code}.meta')
        return dest
    except BaseException:
        shutil.rmtree(dest)
        raise


if __name__ == '__main__':
    print(stage(sys.argv[1]))
