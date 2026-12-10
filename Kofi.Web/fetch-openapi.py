"""Snapshot of the API for the client generator: the shop and the warehouse
service (ADR-0016) each describe their own endpoints; the client gets both."""
import json
import os
import urllib.request

sources = [os.environ.get('API_URL', 'http://localhost:5276'), os.environ.get('WAREHOUSE_URL', 'http://localhost:5277')]
merged = None
for url in sources:
    with urllib.request.urlopen(url + '/openapi/v1.json') as response:
        spec = json.load(response)
    if merged is None:
        merged = spec
        continue
    merged['paths'].update(spec.get('paths', {}))
    merged.setdefault('components', {}).setdefault('schemas', {}).update(spec.get('components', {}).get('schemas', {}))

with open('openapi.json', 'w') as f:
    json.dump(merged, f, indent=4, ensure_ascii=False)
    f.write('\n')
