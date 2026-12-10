# 📒 Páxines Marielles de la Guardia Civil de Móstoles

Buscador de **datos de contautu** y **persones de referencia** de la
Guardia Civil de Móstoles (Madrid), con dos versiones equivalentes:

| Plataforma | Teunoloxía | Carpeta | Executable |
|---|---|---|---|
| 🐧 **Linux** | ☕ Java 17+ (ensin dependencies) | [`linux-java/`](../linux-java/) | `buscador.jar` |
| 🪟 **Windows** | .NET 8 (C#) | [`windows-dotnet/`](../windows-dotnet/) | `BuscadorGuardiaCivilMostoles.exe` (.NET ye multiplataforma: la mesma versión pruébese tamién en Linux/macOS) |

**28 contautos** consultaos el **2026-12-10**: 20 servicios/oficines y
8 persones de referencia **identificaes pol so cargu** (xefatura del
puestu, Intervención d'Armes, Destacamentu de Tráficu, atención a la
ciudadanía, denuncies, víctimes y trámites d'armes).

- 📍 **Cuartel (puestu territorial):** cai de les Lilas, 28933 Móstoles
  (ensin teléfonu llocal espublizáu nes fontes consultaes: usa'l **062**)
- 🚗 **Destacamentu de Tráficu (DESTO):** C/ Bécquer 7 posterior,
  28932 Móstoles — ☎ 91 614 24 08 · m-dtt-mostoles@guardiacivil.org
- 🔫 **Intervención d'Armes:** C/ Lilas 57, 28933 Móstoles —
  ☎ 91 613 01 02 (direición según el Conceyu de Móstoles)
- ☎ **062** emerxencies de la Guardia Civil (24 h) · **900 101 062**
  información xeneral gratuita · **112** emerxencies xenerales

> ⚠️ **Comprueba siempre'l datu na fonte enantes d'usalu.** Fontes
> consultaes el 2026-12-10: el
> [Conceyu de Móstoles](https://www.mostoles.es/es/localizaciones/organismos-oficiales/cuerpos-seguridad/guardia-civil),
> el [direutoriu oficial y el portal de la Guardia Civil](https://web.guardiacivil.es/es/colaboracion/atencionciudadano_1/)
> (unidá DESTO Móstoles: Bécquer 7 posterior, 916142408) y
> [OpenStreetMap (way 284264520)](https://www.openstreetmap.org/way/284264520)
> pal cuartel de la cai de les Lilas.
> Cada fila de [`datos/contactos.csv`](../datos/contactos.csv) lleva la so URL.
>
> 👤 **Ensin nomes personales inventaos:** les fontes consultaes nun
> espublizen el nome de los responsables de cada oficina, asina que les
> «persones de referencia» búscase **pol cargu**. Si necesitas un nome
> concretu, pídelu en Atención a la Ciudadanía y vas poder añadilu tu
> mesmu al CSV (ve la guía).

> ℹ️ La **Guardia Civil** ye un cuerpu estatal. Nun la confundas cola
> **Policía Municipal/Llocal de Móstoles** nin cola **Policía
> Nacional** de Móstoles: son cuerpos distintos, con otros teléfonos.

## 🌍 Documentación por idioma

| Idioma | README | Guía didáctica |
|---|---|---|
| 🇪🇸 Español | [README.es.md](README.es.md) | [guia-didactica-es.md](guia-didactica-es.md) |
| 🇬🇧 English | [README.en.md](README.en.md) | [guia-didactica-en.md](guia-didactica-en.md) |
| 🇪🇺 Euskara | [README.eu.md](README.eu.md) | [guia-didactica-eu.md](guia-didactica-eu.md) |
| 🟦 Asturianu / Bable | **esti ficheru** | [guia-didactica-ast.md](guia-didactica-ast.md) |

La interfaz de dambos programes tamién fala los cuatro idiomes:
`--idioma es|en|eu|ast` (los datos —denominaciones y cargos
oficiales— queden en castellanu).

## ⚡ Usu rápidu (30 segundos)

```bash
# Linux / Java — compilar y probar (nun precisa internet nin Maven)
cd linux-java && ./compilar.sh
java -jar buscador.jar --buscar becquer
java -jar buscador.jar --listar --tipo persona
java -jar buscador.jar                  # mou interactivu

# Windows / .NET — en PowerShell o CMD, dientro de windows-dotnet\
compilar-windows.bat                     # o: dotnet publish -c Release
publish\BuscadorGuardiaCivilMostoles.exe --buscar trafico
```

Busqueda ensin acentos nin mayúscules: `trafico` atopa a «Tráfico» y
`becquer` atopa a «Bécquer». Exemplos: `--buscar becquer`,
`--buscar armas --tipo servicio`, `--buscar jefatura --tipo persona`,
`--buscar 062`.

## ✅ Pruebes

```bash
./probar-todo.sh        # datos + Java + .NET (en Windows: los .bat de windows-dotnet\)
```

## 🔄 Códigu espeyu (GitHub ⇄ GitLab)

Repositoriu principal en **GitHub** (`BENDER35/paginas-amarillas-guardia-civil-mostoles`)
y espeyu automáticu **bidireicional** en **GitLab**
(`BENDER_5000/paginas-amarillas-guardia-civil-mostoles`):
GitHub→GitLab per GitHub Actions al empobinar; GitLab→GitHub pol
trabayu de GitLab CI más un sondeo cada 10 minutos dende GitHub
Actions. Arquitectura, secretos y verificación: [MIRROR.md](MIRROR.md).

## 📦 Versión llista pa descargar

Cada etiqueta `v*` espubliza un ZIP en GitHub Releases col `.jar` de
Java, el `.exe` de Windows, los datos y la documentación nos cuatro
idiomes. Ensin etiqueta tamién puedes descargar el proyectu con
*Code → Download ZIP*.

## 📄 Llicencia

MIT — úsalu, cópialu y camúdalu llibremente. Esti proyectu ye
independiente y nun ta afiliáu a la Guardia Civil nin al Conceyu de
Móstoles. Los datos llocales d'OpenStreetMap espublícense baxo
llicencia ODbL: comprueba'l datu na fonte enantes d'usalu.
