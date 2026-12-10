#!/usr/bin/env python3
"""Genera datos/contactos.json a partir de datos/contactos.csv (fuente única).

Uso:  python3 herramientas/generar-json.py
El JSON es un derivado: no lo edites a mano, edita el CSV y vuelve a generar.
"""
import csv, json, pathlib

raiz = pathlib.Path(__file__).resolve().parent.parent
csv_path = raiz / "datos" / "contactos.csv"
json_path = raiz / "datos" / "contactos.json"

FUENTES_OK = (
    "https://www.mostoles.es",
    "https://web.guardiacivil.es",
    "https://sede.guardiacivil.gob.es",
    "https://administracion.gob.es",
    "https://www.openstreetmap.org/way/284264520",
)

con_csv = csv_path.open(encoding="utf-8", newline="")
filas = []
for i, f in enumerate(csv.DictReader(con_csv, delimiter=";"), start=2):
    f = {k.strip(): (v or "").strip() for k, v in f.items()}
    assert f["id"] and f["nombre"] and f["tipo"] in ("servicio", "persona"), f"Fila {i} inválida: {f}"
    assert f["fuente"].startswith(FUENTES_OK), f"Fila {i} sin fuente verificada: {f}"
    filas.append(f)

salida = {
    "descripcion": "Páginas Amarillas de la Guardia Civil de Móstoles: contactos y personas de referencia (por cargo)",
    "fuente": "Ayuntamiento de Móstoles (mostoles.es) + directorio oficial y portal de la Guardia Civil (web.guardiacivil.es / sede.guardiacivil.gob.es) + OpenStreetMap way 284264520",
    "verificado": "2026-12-10",
    "nota": "Comprueba cada dato en la fuente antes de usarlo. Los nombres personales no se publican en las fuentes consultadas: las «personas de referencia» se identifican por su cargo. Generado desde contactos.csv con herramientas/generar-json.py",
    "total": len(filas),
    "contactos": filas,
}
json_path.write_text(json.dumps(salida, ensure_ascii=False, indent=2) + "\n", encoding="utf-8")
print(f"OK: {len(filas)} contactos -> {json_path}")
