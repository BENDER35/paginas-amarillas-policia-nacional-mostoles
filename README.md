# 📒 Páginas Amarillas de la Policía Nacional de Móstoles

Buscador de **datos de contacto** y **personas de referencia** de la
Policía Nacional de Móstoles (Madrid), con dos versiones equivalentes:

| Plataforma | Tecnología | Carpeta | Ejecutable |
|---|---|---|---|
| 🐧 **Linux** | ☕ Java 17+ (sin dependencias) | [`linux-java/`](linux-java/) | `buscador.jar` |
| 🪟 **Windows** | .NET 8 (C#) | [`windows-dotnet/`](windows-dotnet/) | `BuscadorPolNacMostoles.exe` (.NET es multiplataforma: la misma versión se prueba también en Linux/macOS) |

**28 contactos** consultados el **2026-12-10**: 20 servicios/oficinas y
8 personas de referencia **identificadas por su cargo** (jefatura,
atención al ciudadano/denuncias, DNI-pasaporte, extranjería, cartas de
invitación, seguridad ciudadana, policía judicial y atención a víctimas).

- 📍 **Comisaría:** C/ Granada 9, 28935 Móstoles — ☎ 91 648 00 00
  (DNI/Pasaporte: 91 648 00 51 · Extranjería: 91 618 08 64 ·
  Cartas de invitación: 91 618 01 40)
- ☎ **091** Policía Nacional · **112** emergencias

> ⚠️ **Verifica siempre el dato en la fuente antes de usarlo.** Los
> teléfonos locales y horarios proceden de la nota de
> [OpenStreetMap (way 231219358, v6, 2025-02-03)](https://www.openstreetmap.org/way/231219358);
> los servicios nacionales, de las webs oficiales
> ([policia.es](https://www.policia.es/) ·
> [sede.policia.gob.es](https://sede.policia.gob.es/portalCiudadano/_es/index.php) ·
> [denuncias.policia.es](https://denuncias.policia.es/)), comprobadas el
> 2026-12-10. Cada fila de [`datos/contactos.csv`](datos/contactos.csv)
> lleva su URL de origen.
>
> 👤 **Sin nombres personales inventados:** las fuentes consultadas no
> publican el nombre de los responsables de cada oficina, así que las
> «personas de referencia» se buscan **por cargo**. Si necesitas un
> nombre concreto, pídelo en Atención al Ciudadano y podrás añadirlo tú
> mismo al CSV (ver la guía).

> ℹ️ La **Policía Nacional** es un cuerpo estatal. No la confundas con la
> **Policía Municipal/Local de Móstoles**, que es un servicio del
> ayuntamiento, distinto y con otros teléfonos.

## 🌍 Documentación por idioma / Documentation by language

| Idioma | README | Guía didáctica |
|---|---|---|
| 🇪🇸 Español | [docs/README.es.md](docs/README.es.md) | [docs/guia-didactica-es.md](docs/guia-didactica-es.md) |
| 🇬🇧 English | [docs/README.en.md](docs/README.en.md) | [docs/guia-didactica-en.md](docs/guia-didactica-en.md) |
| 🇪🇸 Euskara | [docs/README.eu.md](docs/README.eu.md) | [docs/guia-didactica-eu.md](docs/guia-didactica-eu.md) |
| 🟦 Asturianu / Bable | [docs/README.ast.md](docs/README.ast.md) | [docs/guia-didactica-ast.md](docs/guia-didactica-ast.md) |

La interfaz de ambos programas también habla los cuatro idiomas:
`--idioma es|en|eu|ast` (los datos —denominaciones y cargos oficiales—
quedan en castellano).

## ⚡ Uso rápido (30 segundos)

```bash
# Linux / Java — compilar y probar (no necesita internet ni Maven)
cd linux-java && ./compilar.sh
java -jar buscador.jar --buscar granada
java -jar buscador.jar --listar --tipo persona
java -jar buscador.jar                  # modo interactivo

# Windows / .NET — en PowerShell o CMD, dentro de windows-dotnet\
compilar-windows.bat                     # o: dotnet publish -c Release
publish\BuscadorPolNacMostoles.exe --buscar extranjeria
```

Búsqueda sin acentos ni mayúsculas: `mostoles`, `MOSTOLES` y `Móstoles`
encuentran lo mismo; `extranjeria` encuentra «Extranjería».
Ejemplos: `--buscar granada`, `--buscar 091`, `--buscar dni --tipo servicio`,
`--buscar jefatura --tipo persona`.

## ✅ Pruebas

```bash
./probar-todo.sh        # datos + Java + .NET (en Windows: los .bat de windows-dotnet\)
```

## 🔄 Código espejo (GitHub ⇄ GitLab)

Repositorio principal en **GitHub** y espejo automático **bidireccional**
en **GitLab** (GitHub→GitLab por GitHub Actions; GitLab→GitHub por
GitLab CI + sondeo cada 10 minutos desde GitHub Actions).
Arquitectura, secretos necesarios y cómo se verifica: [docs/MIRROR.md](docs/MIRROR.md).

## 📦 Versión lista para descargar

Cada etiqueta `v*` publica un ZIP en GitHub Releases con el `.jar` de Java,
el `.exe` de Windows, los datos y la documentación en los cuatro idiomas.
Sin etiqueta también puedes descargar el proyecto con *Code → Download ZIP*.

## 📄 Licencia

MIT — úsalo, cópialo y modifícalo libremente. Las denominaciones oficiales
pertenecen al Cuerpo Nacional de Policía; este proyecto no está afiliado a
la Policía Nacional ni al Ayuntamiento de Móstoles. Los datos locales de
OpenStreetMap se publican bajo licencia ODbL: verifica el dato en la fuente.

<!-- PLATAFORMAS:INICIO -->
## Plataformas: Windows · Android (APK) · Termux y espejo GitHub <-> GitLab

| Plataforma | Versión en este repo | Uso |
|---|---|---|
| Linux | Programa principal del repo (`probar-todo.sh`) | Ejecuta el programa como indica el README principal |
| Windows | `windows/paginas-amarillas-policia-nacional-mostoles.cmd` / `windows/paginas-amarillas-policia-nacional-mostoles.ps1`, o el proyecto .NET: `windows-dotnet/BuscadorPolNacMostoles/BuscadorPolNacMostoles.csproj` | `powershell -ExecutionPolicy Bypass -File windows\paginas-amarillas-policia-nacional-mostoles.ps1 --list` · `windows\paginas-amarillas-policia-nacional-mostoles.cmd` |
| Android (APK) | `android/paginas-amarillas-policia-nacional-mostoles.apk` (WebView + puente a Termux) | Instala el APK y pulsa «Ejecutar en Termux» (requiere Termux de F-Droid) |
| Termux | `termux/paginas-amarillas-policia-nacional-mostoles.sh` | `bash termux/paginas-amarillas-policia-nacional-mostoles.sh --install` · `bash termux/paginas-amarillas-policia-nacional-mostoles.sh --list` · `bash termux/paginas-amarillas-policia-nacional-mostoles.sh --run 1` |

- **Espejo bidireccional automático:** GitHub: https://github.com/BENDER35/paginas-amarillas-policia-nacional-mostoles · GitLab: https://gitlab.com/BENDER_5000/paginas-amarillas-policia-nacional-mostoles
- GitLab → GitHub: *push mirror* nativo de GitLab (Settings → Repository → Mirroring) + respaldo `mirror-pull-gitlab.yml`.
- GitHub → GitLab: workflow `mirror-to-gitlab.yml` + `scripts/mirror.sh --to gitlab` (sin `--force`; si diverge, avisa).
- Verificar sin escribir: `bash scripts/mirror.sh --to gitlab --verify` y `bash scripts/mirror.sh --to github --verify`.
- Detalle completo y comandos de compilación: [`PLATAFORMAS.md`](PLATAFORMAS.md).
<!-- PLATAFORMAS:FIN -->
