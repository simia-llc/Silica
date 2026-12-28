"""Validate a built Silica package against its source files and declared signatures."""
import json
from pathlib import Path

ROOT = Path(__file__).resolve().parents[1]
LIBRARY = 'Silica'
SIGNATURE_FIELDS = ['Response', 'ParameterID', 'ArgumentName', 'Order', 'DataType', 'Optional']


def ordered(signature):
    return sorted(signature, key=lambda item: (item['Response'], item['Order']))


def validate(package):
    folder = ROOT / 'src/functions'
    expected = {path.stem for path in folder.glob('*.cs')}
    functions = package['Library']['Functions']
    actual = [function['FunctionID'] for function in functions]
    if package['LibraryId'] != LIBRARY or len(actual) != len(set(actual)) or set(actual) != expected:
        raise ValueError(f'{LIBRARY}: exact Function set required; expected {sorted(expected)}, got {sorted(actual)}')
    contracts = json.loads((ROOT / 'contracts/native-signatures.json').read_text(encoding='utf-8'))[LIBRARY]
    version = json.loads((ROOT / 'contracts/release.json').read_text(encoding='utf-8'))['contractVersion']
    for function in functions:
        signature = [{key: item[key] for key in SIGNATURE_FIELDS} for item in function['FunctionSignature']]
        if ordered(signature) != ordered(contracts[function['FunctionID']]):
            raise ValueError('Signature mismatch: ' + function['FunctionID'])
        body = json.loads(function['Body'])
        if f'oContractVersion = {version};' not in body['Code']:
            raise ValueError('Every acquisition must use the single current contract version')
        source = folder / (function['FunctionID'] + '.cs')
        if body['Code'].strip().replace('\r\n', '\n') != source.read_text(encoding='utf-8').strip():
            raise ValueError('Source mismatch: ' + str(source))
        if function.get('Disabled') or function.get('Invalid'):
            raise ValueError('Disabled/invalid Function: ' + function['FunctionID'])
    return functions
