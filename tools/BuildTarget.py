"""Build maintained Silica lanes from source and the single current contract.

This creates packages; native compilation, readback and runtime are separate.
"""
import argparse
import hashlib
import json
from pathlib import Path
from NativePackage import ROOT, validate

TARGETS = json.loads((ROOT / 'contracts/native-targets.json').read_text(encoding='utf-8'))
RELEASE = json.loads((ROOT / 'contracts/release.json').read_text(encoding='utf-8'))
# GetLocationFactory names Sandbox types without their namespace; every other
# Function body writes them in full, so it alone needs a using directive.
FUNCTION_USINGS = {'GetLocationFactory': 'using Ice.Customization.Sandbox;'}


def build(target, company, owner):
    profile = TARGETS[target]
    signatures = json.loads((ROOT / 'contracts/native-signatures.json').read_text(encoding='utf-8'))['Silica']
    functions = []
    for name in sorted(signatures):
        code = (ROOT / 'src/functions' / (name + '.cs')).read_text(encoding='utf-8')
        functions.append({
            'FunctionID': name, 'Description': 'Silica typed capability acquisition',
            'Kind': 2, 'RequireTransaction': False, 'SingleRowMode': False,
            'Private': False, 'Disabled': False, 'Invalid': False, 'Thumbnail': None,
            'FunctionSignature': signatures[name],
            'Body': json.dumps({'Code': code, 'Usings': FUNCTION_USINGS.get(name, '')}, separators=(',', ':')),
        })
    package = {
        'Mode': 'Backup', 'Version': profile['epicorVersion'], 'SystemCode': 'ERP', 'LibraryId': 'Silica',
        'Library': {
            'OriginalID': 'Silica', 'Description': 'Silica ' + RELEASE['packageVersion'] + ': typed supported Sandbox capabilities',
            'GlobalID': '74330f64-cdbd-4b9a-9b38-3a7b970e7a2e',
            'EpicorVersion': profile['epicorVersion'], 'Revision': 1,
            'Published': True, 'Private': False, 'Disabled': False, 'Mode': 0,
            'AllowCustomCodeWidgets': False, 'AllowCustomCodeFunctions': True, 'DirectDBAccess': 0,
            'OwnedByCompany': company, 'Owner': owner, 'SharedWithGroup': '',
            'Functions': functions, 'LibraryMappings': [{'Company': company, 'Allowed': True}],
        },
    }
    validate(package)
    return package


def main():
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument('--target', required=True, choices=tuple(TARGETS))
    parser.add_argument('--company', required=True)
    parser.add_argument('--owner', required=True)
    parser.add_argument('--out-dir', type=Path)
    args = parser.parse_args()
    for name in ('company', 'owner'):
        if not getattr(args, name).strip(): parser.error('--' + name + ' must not be empty')
    out = args.out_dir or ROOT / 'dist/targets' / args.target
    manifest_path = out / 'build-manifest.json'
    if manifest_path.exists() and json.loads(manifest_path.read_text(encoding='utf-8'))['target'] != args.target:
        parser.error('Output directory belongs to a different native target')
    package = build(args.target, args.company, args.owner)
    out.mkdir(parents=True, exist_ok=True)
    destination = out / 'Silica.efxj'
    destination.write_text(json.dumps(package, separators=(',', ':'), ensure_ascii=False), encoding='utf-8-sig')
    profile = TARGETS[args.target]
    manifest = {
        'target': args.target, 'epicorVersion': profile['epicorVersion'],
        'sandboxAssemblyVersion': profile['sandboxAssemblyVersion'],
        'serverFolders': profile['serverFolders'],
        'company': args.company, 'owner': args.owner,
        'contractVersion': RELEASE['contractVersion'],
        'notes': 'Built locally. Check import, compilation and runtime on the receiving server separately.',
        'packageSha256': hashlib.sha256(destination.read_bytes()).hexdigest(),
        'codeSha256': {f['FunctionID']: hashlib.sha256(json.loads(f['Body'])['Code'].replace('\r\n', '\n').encode()).hexdigest() for f in package['Library']['Functions']},
    }
    manifest_path.write_text(json.dumps(manifest, indent=2) + '\n', encoding='utf-8', newline='\n')
    print(destination)


if __name__ == '__main__': main()
