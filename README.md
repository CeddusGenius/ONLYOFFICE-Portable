# ONLYOFFICE-Portable

Lanceur natif en C# permettant d'exécuter ONLYOFFICE Desktop Editors en mode 100 % autonome sous Windows.

## Fonctionnalités

- **Démarrage invisible :** Binaire compilé sans fenêtre d'invite de commandes (`/target:winexe`).
- **Stockage isolé :** Redirige tous les dossiers système (`LOCALAPPDATA`, `APPDATA`, `USERPROFILE`, `TEMP`) vers un sous-répertoire local `Data\`.
- **Registre propre :** Sauvegarde vos préférences dans `Data\settings.reg` à chaque fermeture et efface les traces laissées dans la base de registre Windows.
- **Glisser-déposer :** Permet d'ouvrir vos fichiers bureautiques directement sur l'icône de `ONLYOFFICE_Portable.exe`.

## Guide d'installation

### 1. Télécharger les fichiers
Récupérez l'archive portable officielle (`DesktopEditors_x64.zip`) sur le site [ONLYOFFICE](https://github.com/ONLYOFFICE/DesktopEditors) et extrayez tout son contenu dans un sous-dossier `App\`.

### 2. Organisation du répertoire
Placez ces éléments à la racine de votre dossier (ex. `ONLYOFFICE_Portable\`) :

- `App\` : Le dossier contenant l'application extraite (avec `DesktopEditors.exe`).
- `launcher.cs` : Le code principal du programme portable.
- `extract.cs` : L'utilitaire d'extraction de l'icône haute définition.
- `build.bat` : Le script d'assemblage automatique.

### 3. Générer l'exécutable
Double-cliquez sur **build.bat** pour extraire l'icône originale et compiler **ONLYOFFICE_Portable.exe**.

Une fois l'opération réussie, supprimez les fichiers `launcher.cs`, `extract.cs` et `build.bat` pour ne conserver que votre lanceur et le dossier `App\`.
