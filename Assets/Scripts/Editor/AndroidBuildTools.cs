using System.IO;
using UnityEngine;
using UnityEditor;
using UnityEditor.Build;

namespace ElMinero.Editor
{
    /// <summary>
    /// Herramientas de automatización para la exportación y compilación de El Minero en Android / Móvil.
    /// Configura identificador de paquete, orientación horizontal fija, APIs de Android,
    /// iconos y opciones de exportación para Android Studio o APK directo.
    /// </summary>
    public static class AndroidBuildTools
    {
        public const string PackageId = "com.JaquelineCamarillo.ElMinero";
        public const string AppName = "El Minero";
        public const string Company = "UTNG";

        private static readonly string[] EscenasBuild = new string[]
        {
            "Assets/Scenes/Splash.unity",
            "Assets/Scenes/MenuPrincipal.unity",
            "Assets/Scenes/Intro.unity",
            "Assets/Scenes/Nivel1_MinaRayas.unity",
            "Assets/Scenes/Nivel2_ElNopal.unity",
            "Assets/Scenes/Nivel3_LaValenciana.unity",
            "Assets/Scenes/Final_Templo.unity"
        };

        [MenuItem("Herramientas/El Minero/Android/1. Configurar PlayerSettings para Móvil", priority = 40)]
        public static void ConfigurarPlayerSettingsAndroid()
        {
            Debug.Log("[AndroidBuildTools] Configurando PlayerSettings para Android...");

            // Datos generales del juego
            PlayerSettings.productName = AppName;
            PlayerSettings.companyName = Company;

            // Orientación Landscape (Horizontal)
            PlayerSettings.defaultInterfaceOrientation = UIOrientation.LandscapeLeft;
            PlayerSettings.allowedAutorotateToLandscapeLeft = true;
            PlayerSettings.allowedAutorotateToLandscapeRight = true;
            PlayerSettings.allowedAutorotateToPortrait = false;
            PlayerSettings.allowedAutorotateToPortraitUpsideDown = false;

            // Identificador de paquete
            PlayerSettings.SetApplicationIdentifier(NamedBuildTarget.Android, PackageId);

            // Versiones de Android
            PlayerSettings.Android.minSdkVersion = AndroidSdkVersions.AndroidApiLevel24; // Android 7.0 (Nougat)
            PlayerSettings.Android.targetSdkVersion = AndroidSdkVersions.AndroidApiLevelAuto;
            PlayerSettings.Android.targetArchitectures = AndroidArchitecture.ARM64 | AndroidArchitecture.ARMv7;

            // Configuración de pantalla completa
            PlayerSettings.Android.renderOutsideSafeArea = true;

            // Asignar Icono del juego si existe
            Texture2D icono = AssetDatabase.LoadAssetAtPath<Texture2D>("Assets/Sprites/UI/Logo_ElMinero.png");
            if (icono != null)
            {
                PlayerSettings.SetIcons(NamedBuildTarget.Android, new Texture2D[] { icono }, IconKind.Application);
            }

            AssetDatabase.SaveAssets();
            Debug.Log($"[AndroidBuildTools] ¡Configuración Android completada con éxito! Package: {PackageId}, Orientación: Horizontal.");
        }

        [MenuItem("Herramientas/El Minero/Android/2. Compilar APK directamente (Requiere módulo Android)", priority = 41)]
        public static void CompilarAPK()
        {
            ConfigurarPlayerSettingsAndroid();

            if (!BuildPipeline.IsBuildTargetSupported(BuildTargetGroup.Android, BuildTarget.Android))
            {
                string mensaje = "El módulo 'Android Build Support' no está instalado en este Editor de Unity.\n\n" +
                                 "Para instalarlo en 1 minuto:\n" +
                                 "1. Abre 'Unity Hub'.\n" +
                                 "2. Ve a 'Installs', busca la versión 6000.6.3f1 y haz clic en el engrane (⚙) > 'Add modules'.\n" +
                                 "3. Marca 'Android Build Support' (con Android SDK & NDK Tools y OpenJDK) e instala.\n\n" +
                                 "Una vez instalado, este botón generará el archivo .apk automáticamente en la carpeta Builds/Android/.";
                EditorUtility.DisplayDialog("Módulo Android requerido", mensaje, "Entendido");
                Debug.LogWarning("[AndroidBuildTools] " + mensaje);
                return;
            }

            string outDir = "Builds/Android";
            if (!Directory.Exists(outDir))
            {
                Directory.CreateDirectory(outDir);
            }

            string apkPath = Path.Combine(outDir, "ElMinero.apk").Replace('\\', '/');

            BuildPlayerOptions opt = new BuildPlayerOptions
            {
                scenes = EscenasBuild,
                locationPathName = apkPath,
                target = BuildTarget.Android,
                targetGroup = BuildTargetGroup.Android,
                options = BuildOptions.None
            };

            EditorUserBuildSettings.buildAppBundle = false; // Generar .apk en lugar de .aab para instalar directo en teléfono
            EditorUserBuildSettings.exportAsGoogleAndroidProject = false;

            Debug.Log($"[AndroidBuildTools] Iniciando compilación de APK en: {apkPath}...");
            var report = BuildPipeline.BuildPlayer(opt);

            if (report.summary.result == UnityEditor.Build.Reporting.BuildResult.Succeeded)
            {
                Debug.Log($"[AndroidBuildTools] ¡APK generado exitosamente! Tamaño: {report.summary.totalSize / (1024 * 1024)} MB");
                EditorUtility.RevealInFinder(apkPath);
            }
            else
            {
                Debug.LogError($"[AndroidBuildTools] La compilación falló: {report.summary.result}");
            }
        }

        [MenuItem("Herramientas/El Minero/Android/3. Exportar Proyecto para Android Studio", priority = 42)]
        public static void ExportarProyectoAndroidStudio()
        {
            ConfigurarPlayerSettingsAndroid();

            if (!BuildPipeline.IsBuildTargetSupported(BuildTargetGroup.Android, BuildTarget.Android))
            {
                string mensaje = "El módulo 'Android Build Support' no está instalado en este Editor de Unity.\n" +
                                 "Unity necesita las plantillas de Gradle para exportar el proyecto.\n\n" +
                                 "Instala el módulo en Unity Hub > Installs > ⚙ > Add modules > Android Build Support.";
                EditorUtility.DisplayDialog("Módulo Android requerido", mensaje, "Entendido");
                Debug.LogWarning("[AndroidBuildTools] " + mensaje);
                return;
            }

            string outDir = "Builds/Android/ElMinero_AndroidStudio";
            if (!Directory.Exists(outDir))
            {
                Directory.CreateDirectory(outDir);
            }

            BuildPlayerOptions opt = new BuildPlayerOptions
            {
                scenes = EscenasBuild,
                locationPathName = outDir,
                target = BuildTarget.Android,
                targetGroup = BuildTargetGroup.Android,
                options = BuildOptions.AcceptExternalModificationsToPlayer
            };

            EditorUserBuildSettings.exportAsGoogleAndroidProject = true;

            Debug.Log($"[AndroidBuildTools] Exportando proyecto para Android Studio en: {outDir}...");
            var report = BuildPipeline.BuildPlayer(opt);

            if (report.summary.result == UnityEditor.Build.Reporting.BuildResult.Succeeded)
            {
                Debug.Log("[AndroidBuildTools] ¡Proyecto Android Studio exportado con éxito! Puedes abrir la carpeta en Android Studio.");
                EditorUtility.RevealInFinder(outDir);
            }
            else
            {
                Debug.LogError($"[AndroidBuildTools] Error al exportar: {report.summary.result}");
            }
        }

        [MenuItem("Herramientas/El Minero/Android/4. Alternar Controles Móviles en Escena Actual", priority = 43)]
        public static void AlternarControlesEnEditor()
        {
            var controles = Object.FindObjectsByType<UI.TouchControls>(FindObjectsInactive.Include, FindObjectsSortMode.None);
            if (controles.Length == 0)
            {
                Debug.LogWarning("[AndroidBuildTools] No se encontraron componentes TouchControls en la escena actual.");
                return;
            }

            foreach (var tc in controles)
            {
                tc.ForceShowInEditor = !tc.ForceShowInEditor;
                Debug.Log($"[AndroidBuildTools] Controles táctiles en '{tc.gameObject.name}': ForceShowInEditor = {tc.ForceShowInEditor}");
            }
        }
    }
}
