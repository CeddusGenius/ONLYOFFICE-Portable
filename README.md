# ONLYOFFICE-Portable

Outil Windows et tutoriel pour rendre la suite bureautique 100 % autonome.

## Fonctionnalités
* **Lancement silencieux :** Binaire compilé avec `csc.exe` (`/target:winexe`), sans aucune fenêtre console.
* **Isolation des données :** Redirige les variables d'environnement (`LOCALAPPDATA`, `APPDATA`, `USERPROFILE`, `TEMP`) vers un répertoire local `Data\`.
* **Nettoyage du registre :** Sauvegarde la configuration dans `Data\settings.reg` puis efface la clé `HKCU\Software\ONLYOFFICE` à la fermeture.
* **Ouverture directe :** Prend en charge le glisser-déposer de documents sur `ONLYOFFICE_Portable.exe`.

## Préparation

### 1. Télécharger les fichiers
Récupérez l'archive portable officielle (`DesktopEditors_x64.zip`) sur le site [ONLYOFFICE](https://github.com/ONLYOFFICE/DesktopEditors) et extrayez tout son contenu dans un sous-dossier `App\`.

### 2. Organisation du répertoire
Placez ces éléments à la racine de votre dossier (ex. `ONLYOFFICE_Portable\`) :
* `App\` : Contient les binaires extraits (dont `DesktopEditors.exe`).
* `launcher.cs` : Source du lanceur.
* `build.bat` : Script d'automatisation de la compilation.

### 3. Compiler le lanceur
Exécutez **`build.bat`** par un double-clic pour produire **`ONLYOFFICE_Portable.exe`** avec son icône extraite automatiquement.

Supprimez ensuite `launcher.cs` et `build.bat` une fois la compilation terminée.
