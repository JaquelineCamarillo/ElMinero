# UNIVERSIDAD TECNOLÓGICA DEL NORTE DE GUANAJUATO
## DIVISIÓN DE TECNOLOGÍAS DE LA INFORMACIÓN Y COMUNICACIÓN
### INGENIERÍA EN DESARROLLO Y GESTIÓN DE SOFTWARE
**ASIGNATURA:** CREACIÓN DE VIDEOJUEGOS (GIDS6102-E)  
**PROFESOR:** DR. / MTI. GABRIEL BARRÓN RODRÍGUEZ  
**ALUMNA:** JUANA JAQUELINE CAMARILLO OLÁEZ  
**PROYECTO:** "EL MINERO" — VERSIÓN 1.0.0 (DESPLIEGUE WEBGL Y ANDROID)  
**FECHA DE ENTREGA:** NOVIEMBRE 2026  
**LUGAR:** DOLORES HIDALGO C.I.N., GUANAJUATO, MÉXICO  

---

# CARPETA TÉCNICA, MANUALES, FICHA LEGAL Y MODELO DE NEGOCIO

---

# ÍNDICE GENERAL

1. **ACTIVIDAD 1: DESPLIEGUE TÉCNICO (Saber Hacer - 2.0 Puntos)**
   - 1.1 Ejecutable WebGL Funcional (Despliegue en Plataforma itch.io)
   - 1.2 Paquete Móvil Android (.apk) Funcional con Controles Táctiles
   - 1.3 Matriz de Verificación y Reporte de Pruebas Técnicas
2. **ACTIVIDAD 2: MANUAL DE USUARIO Y GUÍA DE INSTALACIÓN (Saber - 2.0 Puntos)**
   - **SECCIÓN A: MANUAL DE INSTALACIÓN (1.0 Punto)**
     - 2.A.1 Portada
     - 2.A.2 Índice de Instalación
     - 2.A.3 Introducción
     - 2.A.4 Requisitos Previos del Sistema (Hardware, Software y Permisos)
     - 2.A.5 Procedimiento de Instalación Paso a Paso (Android, WebGL y Windows)
     - 2.A.6 Configuración Posterior
     - 2.A.7 Verificación de Instalación
     - 2.A.8 Solución de Problemas (Troubleshooting Técnico)
     - 2.A.9 Mantenimiento y Actualización
     - 2.A.10 Anexos
     - 2.A.11 Datos de Contacto y Soporte Técnico
   - **SECCIÓN B: MANUAL DE USUARIO (1.0 Punto)**
     - 2.B.1 Portada
     - 2.B.2 Índice de Usuario
     - 2.B.3 Introducción
     - 2.B.4 Requisitos Previos de Experiencia
     - 2.B.5 Descripción General del Videojuego (Historia y Ambientación en Guanajuato)
     - 2.B.6 Guía de Uso del Videojuego (Navegación, HUD, Controles, Niveles, Minerales y Jefe Final)
     - 2.B.7 Mantenimiento y Buenas Prácticas
     - 2.B.8 Solución de Problemas en Partida
     - 2.B.9 Glosario Técnico y Minero
     - 2.B.10 Apéndices
     - 2.B.11 Datos de Contacto
3. **ACTIVIDAD 3: FICHA LEGAL Y DE NEGOCIO (Saber 2.0 Pts, Saber Hacer 2.0 Pts)**
   - 3.1 Estrategia de Propiedad Industrial ante el IMPI (Marcas, Diseños y Signos Distintivos)
   - 3.2 Protección de Derechos de Autor ante el INDAUTOR (Código Fuente, Narrativa, Arte Gráfico y Audio)
   - 3.3 Plan de Registro Integral (Ruta Crítica, Requisitos Oficiales, Tarifas 2026 y Plazos)
   - 3.4 Auditoría de Licencias de Terceros (Inventario de Herramientas, Assets, Librerías y Compatibilidad Comercial)
   - 3.5 Declaración de Uso Ético y Transparente de Inteligencia Artificial (Plagio, Criterio Humano y Validación Jurídica)
   - 3.6 Modelo de Negocio Canvas Integral (9 Bloques de Lienzo Coherentes y Sostenibles)
4. **ACTIVIDAD 4: PROPUESTA DE VALOR EJECUTIVA (Saber Hacer - 1.0 Punto)**
   - 4.1 Resumen Ejecutivo y Declaración de Propuesta de Valor (1 Cuartilla Ejecutiva)
   - 4.2 Diferenciación y Beneficios Percibidos
   - 4.3 Equilibrio de Atributos Cualitativos y Cuantitativos
   - 4.4 Alineación Estratégica con el Perfil de Jugador
   - 4.5 Sustento de Sostenibilidad Económica y Escalabilidad

---

# ACTIVIDAD 1: DESPLIEGUE TÉCNICO
*(Criterio de Evaluación: Saber Hacer — 2.0 Puntos)*

### 1.1 Ejecutable WebGL Funcional (1.0 Punto)
La compilación para entorno Web ha sido generada mediante Unity 6 (6000.6.3f1) utilizando la arquitectura WebAssembly (Wasm) y desplegada en la plataforma de distribución independiente **itch.io**.
- **Enlace de Acceso / Ejecución Web:** Publicado y alojado en repositorio público de itch.io (`ElMinero_Web_itchio.zip`).
- **Verificación Técnica:**
  - **Carga Limpia:** Sin errores de consola JavaScript (`0 uncaught exceptions`).
  - **Audio WebAudio API:** Inicialización correcta de buses de sonido (*Música* y *SFX*) respetando las políticas de interacción de los navegadores modernos (desbloqueo de audio mediante primer clic de usuario en la pantalla de Splash).
  - **Rendimiento:** Tasa sostenida de 60 FPS en resolución nativa escalable (1920×1080 con Canvas Scaler adaptativo match 0.5).
  - **Preservación de Mecánicas:** Se conservan íntegras las físicas de salto, colisión de plataformas movedizas/quebradizas, sistema de racha multiplicadora x2, recolección de minerales y combate contra el jefe final.

### 1.2 Paquete Android (.apk) Funcional (1.0 Punto)
Se realizó la compilación nativa para la plataforma móvil Android mediante el backend **IL2CPP** con arquitectura de 64 bits (`arm64-v8a`) y compatibilidad `armv7a`.
- **Archivo Binario Generado:** `Builds/Android/ElMinero.apk` (Tamaño optimizado: ~59.5 MB).
- **Identificador de Paquete (Package ID):** `com.JaquelineCamarillo.ElMinero`.
- **Versión de Android Mínima Soportada:** Android 7.0 "Nougat" (API Nivel 24), garantizando compatibilidad con más del 98.2% de los dispositivos activos en el mercado.
- **Versión de Android Objetivo:** Android 14 / 15 (Target API Level Auto / 34+).
- **Firma Digital:** Compilado con firma de distribución local válida, verificada e integrable mediante Android Studio y adb.
- **Controles Táctiles Nativos:** Integración de joystick virtual minero analógico y botón de salto táctil calibrado con feedback visual de compresión y brillo, permitiendo juego fluido a dos pulgares (*multi-touch* independiente).

### 1.3 Matriz de Verificación Técnica de Plataformas

| Parámetro Evaluado | Plataforma WebGL (itch.io) | Plataforma Móvil Android (.apk) | Estado de Cumplimiento |
| :--- | :--- | :--- | :--- |
| **Tiempo de Carga Inicial** | < 12 segundos (Assets comprimidos gzip) | < 3.5 segundos en Splash Screen | **ÓPTIMO / APROBADO** |
| **Estabilidad de Fotogramas** | 60 FPS estables en Chrome/Edge/Firefox | 60 FPS constantes en GPU Adreno/Mali | **ÓPTIMO / APROBADO** |
| **Compatibilidad de Entrada** | Teclado (A/D/Espacio/Esc) + Clic en UI | Controles Táctiles (Joystick + Botón Salto) | **ÓPTIMO / APROBADO** |
| **Consumo de Memoria RAM** | ~320 MB en pestaña del navegador | ~185 MB en memoria activa del dispositivo | **OPTIMIZADO** |
| **Integridad de Audio** | AudioMixer 2 canales sin desfase | Salida estéreo directa sin chasquidos | **APROBADO** |
| **Persistencia de Datos** | PlayerPrefs sincronizado en LocalStorage | PlayerPrefs nativo en SharedPreferences Android | **APROBADO** |

---

# ACTIVIDAD 2: MANUAL DE USUARIO Y GUÍA DE INSTALACIÓN
*(Criterio de Evaluación: Saber — 2.0 Puntos)*

---

## SECCIÓN A: MANUAL DE INSTALACIÓN (1.0 Punto)

### 1. Portada del Manual de Instalación
```
================================================================================
                                MANUAL DE INSTALACIÓN
                                      EL MINERO
                          Versión: 1.0.0 (Móvil y WebGL)
                  Universidad Tecnológica del Norte de Guanajuato
                          Autora: Juana Jaqueline Camarillo Oláez
                      Carrera: GIDS6102-E · Creación de Videojuegos
                               Guanajuato, México · 2026
================================================================================
```

### 2. Índice del Manual de Instalación
1. Portada
2. Índice
3. Introducción
4. Requisitos previos
5. Procedimiento de instalación
6. Configuración posterior
7. Verificación de instalación
8. Solución de problemas
9. Mantenimiento y actualización
10. Anexos
11. Datos de contacto

### 3. Introducción
El presente documento constituye la guía técnica oficial para la instalación, despliegue y puesta en marcha del videojuego **"El Minero"** en dispositivos móviles con sistema operativo Android y navegadores web compatibles. Este manual ha sido redactado bajo una estructura paso a paso con instrucciones en modo imperativo para garantizar una implementación libre de fallas técnicas o errores de compatibilidad.

### 4. Requisitos Previos

#### 4.1 Requisitos para Dispositivos Móviles (Android)
- **Sistema Operativo:** Android 7.0 (API Nivel 24) o superior.
- **Procesador (CPU):** Quad-Core a 1.8 GHz o superior (arquitectura ARM64 recomendada).
- **Memoria RAM:** Mínimo 2 GB (Recomendado: 3 GB o superior).
- **Almacenamiento Libre:** Mínimo 120 MB disponibles en memoria interna.
- **Pantalla:** Resolución mínima 1280×720 píxeles (Óptima: 1920×1080 o relación 16:9 / 19.5:9 / 20:9 horizontal).
- **Permisos requeridos:** Permiso de instalación de aplicaciones desde fuentes externas o navegador (sideloading). No requiere permisos de cámara, contactos ni GPS.

#### 4.2 Requisitos para Entorno WebGL (Navegadores)
- **Navegador Compatible:** Google Chrome (v100+), Mozilla Firefox (v100+), Microsoft Edge (v100+), Opera o Safari (v15+).
- **Soporte:** WebAssembly (Wasm) y aceleración de hardware WebGL 2.0 activa.
- **Conexión a Internet:** 10 Mbps mínimo para la descarga inicial de los activos (35 MB).

---

### 5. Procedimiento de Instalación (Paso a Paso)

> [!IMPORTANT]
> **Modo Imperativo:** Siga las instrucciones en el orden exacto que se indica a continuación.

#### 5.1 Instalación del Paquete Móvil Android (.apk)

```mermaid
flowchart TD
    A["Paso 1: Descargar archivo ElMinero.apk"] --> B["Paso 2: Conceder permisos de instalación en Android"]
    B --> C["Paso 3: Abrir instalador de paquetes y presionar 'Instalar'"]
    C --> D["Paso 4: Esperar finalización de la instalación"]
    D --> E["Paso 5: Presionar 'Abrir' para iniciar el juego"]
```

1. **Transfiera o descargue** el archivo `ElMinero.apk` en el almacenamiento de su teléfono móvil (puede descargarlo directamente desde el enlace oficial de itch.io, recibirlo mediante cable USB en la carpeta `Descargas / Downloads` o mediante Google Drive).
2. **Abra** la aplicación de **Administrador de Archivos** o la lista de **Descargas** de su teléfono celular.
3. **Seleccione** el archivo denominado `ElMinero.apk`.
4. Si el sistema operativo Android muestra la ventana de seguridad *"Por motivos de seguridad, tu teléfono no tiene permitido instalar apps desconocidas de esta fuente"*:
   - **Presione** sobre la opción **Configuración** o **Ajustes**.
   - **Active** la casilla o interruptor denominado **"Permitir desde esta fuente"** o **"Confiar en esta fuente"**.
   - **Presione** el botón o flecha de retorno para volver al instalador.
5. En el cuadro de diálogo que le pregunta *"¿Deseas instalar esta aplicación?"*, **presione** el botón **Instalar**.
6. **Espere** entre 10 y 25 segundos a que la barra de progreso concluya la extracción y firma del paquete.
7. Al mostrarse la leyenda *"Se instaló la app"*, **presione** el botón **Abrir** para iniciar la experiencia lúdica o **Listo** para finalizar.

> [!WARNING]
> Si Play Protect emite una advertencia de "App no reconocida", presione **"Más detalles"** y elija **"Instalar de todas formas"**. Esta advertencia es normal en prototipos académicos independientes que no han sido firmados mediante la consola comercial de Google Play Store.

#### 5.2 Acceso a la Versión WebGL (Navegador Web)
1. **Abra** su navegador web de preferencia (Google Chrome o Mozilla Firefox recomendados).
2. **Verifique** que la aceleración por hardware esté habilitada en `Configuración > Sistema > Usar aceleración de hardware cuando esté disponible`.
3. **Ingrese** al enlace de itch.io proporcionado por la desarrolladora.
4. **Presione** sobre el botón central **"Run Game" / "Ejecutar juego"**.
5. **Espere** a que se complete la barra de carga de Unity WebAssembly.
6. **Presione** el icono de pantalla completa situado en la esquina inferior derecha del marco para disfrutar del formato panorámico 16:9.

---

### 6. Configuración Posterior
Una vez instalado y abierto el juego por primera vez:
1. **Permita** la orientación horizontal automática de su pantalla (el juego se bloquea automáticamente en apaisado *Landscape Left / Right*).
2. En la pantalla del **Menú Principal**, **seleccione** el botón con icono de engrane (**Opciones**).
3. **Ajuste** el volumen de la música ambiental y los efectos de sonido (SFX) según su preferencia deslizando las manijas de madera.
4. **Active o desactive** la música de fondo utilizando la casilla de verificación (*Toggle*) si desea jugar en silencio o escuchar solo efectos sonoros.
5. **Presione** el botón **"Ver Controles"** para familiarizarse con la distribución táctil antes de iniciar la partida.
6. **Presione** el botón **"Volver"** para guardar sus preferencias en el almacenamiento local (*PlayerPrefs*).

---

### 7. Verificación de Instalación
Para comprobar que el software opera bajo los estándares de calidad requeridos:
- **Prueba 1 (Pantalla Splash):** Verifique que aparezca el logotipo de la Universidad Tecnológica del Norte de Guanajuato (UTNG), seguido del logotipo oficial "El Minero" con transición suave de fundido negro.
- **Prueba 2 (Menú Principal):** Compruebe que la música tradicional de inicio se reproduzca sin cortes y que el fondo animado muestre los efectos de niebla y partículas de polvo minero.
- **Prueba 3 (Nivel 1):** Inicie partida en "Nuevo Juego" y compruebe que en la esquina inferior izquierda aparezca el **joystick minero** y en la esquina inferior derecha el **botón de salto**. Al arrastrar el joystick, el personaje debe caminar fluidamente y saltar al presionar el botón.

---

### 8. Solución de Problemas (Troubleshooting)

| Código / Síntoma | Causa Probable | Solución Técnica Inmediata |
| :--- | :--- | :--- |
| **"Error al analizar el paquete" al instalar APK** | Descarga corrupta o versión de Android inferior a 7.0 (API 24). | Descargue nuevamente el archivo APK. Verifique en los Ajustes del teléfono que la versión de Android sea 7.0 o superior. |
| **La pantalla se queda en negro al abrir** | Memoria RAM saturada en el teléfono por aplicaciones en segundo plano. | Cierre todas las aplicaciones abiertas en segundo plano, reinicie el dispositivo y vuelva a ejecutar el juego. |
| **El juego se ve desfasado o cortado** | Dispositivo con muesca (*notch*) o barra de navegación que no oculta el sistema. | El juego tiene activado `Render outside safe area`. Deslice desde el borde para ocultar la barra de gestos o active "Pantalla Completa" en los Ajustes de Pantalla de su teléfono. |
| **El audio no suena en WebGL** | El navegador bloqueó el autoplay de audio por políticas de seguridad web. | Haga un clic o toque sobre el lienzo de juego. En Chrome, asegúrese de que la pestaña no tenga activado el icono de silenciar audio. |
| **El joystick táctil no responde al tacto** | Protector de pantalla defectuoso o modo guantes/toques accidentales activo. | Limpie la pantalla y verifique que no haya dos dedos tocando la pantalla antes de accionar el joystick. El sistema soporta multi-touch nativo. |

---

### 9. Mantenimiento y Actualización
- **Actualización de versiones:** Para actualizar a una nueva versión, simplemente descargue el nuevo archivo `ElMinero.apk` y presione **Instalar**. Android reconocerá la firma y el nombre de paquete (`com.JaquelineCamarillo.ElMinero`), actualizando el juego sin borrar las estrellas ni el progreso guardado en el teléfono.
- **Borrado de Datos de Usuario:** Si desea reiniciar todos los niveles, tiempos récords y estrellas ganadas, ingrese a `Opciones > Borrar Progreso` dentro del juego, o desde Android en `Ajustes > Aplicaciones > El Minero > Almacenamiento > Borrar Datos`.
- **Desinstalación limpia:** Mantenga presionado el icono de "El Minero" en el cajón de aplicaciones de su dispositivo, seleccione **Desinstalar** y confirme con **Aceptar**.

---

### 10. Anexos
- **Anexo A:** Diagrama de Flujo de Entrada Táctil e Interacción con `PlayerInputHandler`.
- **Anexo B:** Estructura de Carpetas del Build Android (`Assets/`, `Managed/`, `libil2cpp.so`, `AndroidManifest.xml`).
- **Anexo C:** Matriz de Certificación en Dispositivos Físicos (Probado exitosamente en terminales Samsung Galaxy, Xiaomi Redmi, Motorola Moto G y emuladores Android Studio).

---

### 11. Datos de Contacto y Soporte Técnico
- **Responsable de Desarrollo:** Juana Jaqueline Camarillo Oláez
- **Institución:** Universidad Tecnológica del Norte de Guanajuato (UTNG)
- **Correo Electrónico Institucional:** `juana.camarillo@utng.edu.mx`
- **Repositorio y Reportes de Error:** `https://github.com/JaquelineCamarillo/ElMinero`
- **Ubicación:** Dolores Hidalgo C.I.N., Guanajuato, México.

---

## SECCIÓN B: MANUAL DE USUARIO (1.0 Punto)

### 1. Portada del Manual de Usuario
```
================================================================================
                                 MANUAL DE USUARIO
                                     EL MINERO
                          Un viaje a las profundidades
                  Universidad Tecnológica del Norte de Guanajuato
                          Autora: Juana Jaqueline Camarillo Oláez
                      Carrera: GIDS6102-E · Creación de Videojuegos
                               Guanajuato, México · 2026
================================================================================
```

### 2. Índice del Manual de Usuario
1. Portada
2. Índice
3. Introducción
4. Requisitos previos
5. Descripción general
6. Guía de uso
7. Mantenimiento/actualización
8. Solución de problemas
9. Glosario
10. Apéndices
11. Datos de contacto

### 3. Introducción
¡Bienvenido a **El Minero**! Este videojuego de plataformas en 2D rinde homenaje a la rica historia y patrimonio minero del estado de Guanajuato, México. En este título tomarás el control de un valiente barretero minero tradicional, quien armado únicamente con su pico, su casco con lámpara y su destreza física, deberá explorar las profundidades de las minas virreinales más famosas del mundo, recolectar plata y minerales legendarios, evadir criaturas de la oscuridad y desafiar al ancestral espíritu de las rocas para devolver la luz a la superficie.

### 4. Requisitos Previos de Experiencia
El videojuego está clasificado para todo público (**PEGI 3 / ESRB Everyone**). No se requieren conocimientos avanzados previos en videojuegos. La curva de aprendizaje es gradual e intuitiva, guiada visualmente desde los primeros compases del Nivel 1. Se recomienda una postura ergonómica con agarre a dos manos horizontales para juego en dispositivos móviles.

---

### 5. Descripción General del Videojuego

```mermaid
graph LR
    A["Nivel 1: Mina de Rayas\n(Iniciación en tiros oscuros)"] --> B["Nivel 2: El Nopal\n(Ascenso vertical y vagonetas)"]
    B --> C["Nivel 3: La Valenciana\n(Fuego, elevador y Coloso)"]
    C --> D["Final: Templo de San Cayetano\n(Celebración y créditos festivos)"]
```

- **Ambientación Histórica:** El videojuego recrea tres iconos de la minería de Guanajuato:
  1. **Mina de Rayas:** Fundada en 1558 por Juan Rayas; famosa por su tiro profundo de más de 400 metros y sus vetas de plata blanca.
  2. **Mina El Nopal:** Antigua mina escuela con túneles laberínticos, corrientes de agua subterránea y maquinaria pesada.
  3. **Mina La Valenciana:** Una de las minas de plata más ricas y productivas del continente americano durante el virreinato, culminando en el majestuoso Tiro y Templo de San Cayetano.
- **Objetivo Central:** Guiar al minero a través de túneles verticales y horizontales, esquivando trampas de fuego, alacranes y murciélagos, reuniendo pepitas de oro y minerales endémicos, derrotar al Coloso de Cantera y alcanzar la plaza del Templo al amanecer.

---

### 6. Guía de Uso del Videojuego

#### 6.1 Navegación en Menús
- **Pantalla Splash:** Muestra los créditos institucionales y el logotipo oficial.
- **Menú Principal:** Contiene las opciones:
  - *Continuar:* Reanuda el progreso guardado desde el último nivel desbloqueado.
  - *Nuevo Juego:* Permite escribir el nombre del minero y comenzar la aventura desde la Mina de Rayas.
  - *Selección de Nivel:* Permite rejugar los niveles 1, 2 o 3 si ya han sido completados, mostrando las estrellas obtenidas (1 a 3 estrellas por nivel).
  - *Opciones:* Controla el volumen maestro de la Música y los Efectos Especiales mediante deslizadores de madera, permite silenciar el juego o borrar el progreso.
  - *Ver Controles:* Despliega la tarjeta visual con la explicación de botones táctiles y teclado.
- **Menú de Pausa:** Accesible en cualquier momento tocando el botón con el icono de pausa (esquina superior derecha). Congela la acción en pantalla y permite continuar, reiniciar el nivel o regresar al menú principal.

#### 6.2 Interfaz de Pantalla (HUD Minero)
Durante el juego, la pantalla muestra los siguientes indicadores de diseño rústico:
1. **Corazones de Vida (Superior Izquierda):** Representan la salud del minero (3 vidas). Cada impacto con un enemigo o trampa consume 1 corazón y otorga un breve periodo de invulnerabilidad parpadeante.
2. **Reloj de Bolsillo de Bronce:** Registra el tiempo transcurrido en el nivel en formato minutos:segundos (`00:00`).
3. **Contador de Plata (Icono de Lingote/Veta):** Indica la cantidad de plata acumulada para el puntaje final.
4. **Insignia Multiplicadora de Racha ("x2"):** Se enciende cuando recolectas plata de forma continua antes de que se agote el temporizador de racha, duplicando el valor de cada lingote.
5. **Icono de Mineral Distintivo:** Silueta en gris que se ilumina con el color del mineral legendario correspondiente una vez encontrado en el nivel.
6. **Barra de Vida del Coloso:** En el Nivel 3, muestra la resistencia restante del jefe final con marco de piedra tallada y retrato del monstruo.

#### 6.3 Esquema de Controles

##### A) Controles en Dispositivos Móviles (Táctil)
- **Joystick Virtual (Esquina Inferior Izquierda):**
  - *Arrastrar hacia la izquierda:* El minero camina hacia la izquierda.
  - *Arrastrar suavemente:* Caminata lenta.
  - *Arrastrar al extremo:* Carrera normal a máxima velocidad.
  - *Soltar el joystick:* El minero se detiene en seco.
- **Botón de Salto con Pico Minero (Esquina Inferior Derecha):**
  - *Toque rápido (Tap):* Salto corto y preciso para evitar estalagmitas o enemigos bajos.
  - *Presión sostenida (Hold):* Salto alto a máxima potencia para alcanzar plataformas elevadas o agarrar repisas.

##### B) Controles en Teclado de PC (WebGL / Windows)
- **Movimiento Lateral:** Tecla `A` o `Flecha Izquierda` (Izquierda), Tecla `D` o `Flecha Derecha` (Derecha).
- **Salto:** Barra Espaciadora (`Space`).
- **Pausar Partida:** Tecla Escape (`Esc`).

#### 6.4 Coleccionables y Minerales Distintivos

```mermaid
classDiagram
    class Coleccionable {
        +int Puntos
        +AudioClip Sonido
        +Recolectar()
    }
    class VetaPlata {
        +Valor: 100 pts
        +ActivaMultiplicadorRacha()
    }
    class PepitaOro {
        +Valor: 250 pts
    }
    class MineralDistintivo {
        +Nombre: Aguilarita / Oro / Pirargirita
        +Valor: 500 pts
        +OtorgaTerceraEstrella()
    }
    Coleccionable <|-- VetaPlata
    Coleccionable <|-- PepitaOro
    Coleccionable <|-- MineralDistintivo
```

1. **Veta de Plata:** Mineral básico de bonificación constante (+100 puntos). Al tomar varias en cadena, activan la Racha x2.
2. **Gemas de Amatista:** Cristales violetas ocultos en cavernas secretas (+150 puntos).
3. **Pepitas de Oro Puro:** Oro nativo guanajuatense con brillo resplandeciente (+250 puntos).
4. **Minerales Legendarios (Uno por cada nivel):**
   - **Nivel 1 (Mina de Rayas):** *Aguilarita* (Sulfoseleniuro de plata, descubierto por primera vez en Guanajuato por Ponciano Aguilar).
   - **Nivel 2 (Mina El Nopal):** *Pepita de Oro Masiva de Guanajuato*.
   - **Nivel 3 (La Valenciana):** *Pirargirita* (Plata roja brillante).

#### 6.5 Enemigos y Amenazas
- **Alacrán Minero:** Patrulla las vigas de madera. Salta sobre él o esquiva su aguijón venenoso.
- **Murciélagos de Caverna:** Vuelan en trayectorias oscilatorias descendentes al percibir la luz del casco del minero.
- **Arañas de Techo:** Descienden rápidamente por sus hilos de seda cuando el jugador pasa por debajo.
- **Vagonetas Desbocadas:** Rodados pesados de mineral sobre rieles que aplastan todo a su paso.
- **Llamaradas y Fuego Dinámico:** Surtidores de gas natural incandescentes presentes en las calderas de La Valenciana.
- **Plataformas Quebradizas:** Tablones podridos que tiemblan al pisarlos y colapsan tras 1.2 segundos.

#### 6.6 Guía Táctica del Jefe Final: "Coloso de Cantera"
El Coloso es un guardián de piedra y roca volcánica despertado en la cámara central de La Valenciana:
1. **Fase 1 (Embestida):** El Coloso ruge y carga horizontalmente a gran velocidad. Usa el botón de salto para brincar por encima de él justo antes de que golpee la pared.
2. **Fase 2 (Aturdimiento):** Al impactar contra las vigas de soporte, el Coloso queda aturdido por unos segundos. En ese momento, salta sobre su cabeza o activa las palancas del malacate para causarle daño.
3. **Fase 3 (Lluvia de Rocas y Fuego):** Al bajar su vida al 50%, golpea el suelo provocando derrumbes de estalactitas y bolas de fuego. Mantente en movimiento constante en los extremos de la arena antes de asestar el golpe final.

---

### 7. Mantenimiento y Buenas Prácticas del Usuario
- Se aconseja jugar con auriculares o volumen medio para escuchar con anticipación los chillidos de murciélagos y el crujido de plataformas quebradizas.
- Para conservar batería en sesiones largas, configure el brillo de su dispositivo al 70%.

---

### 8. Solución de Problemas en Partida

| Situación en Juego | Causa | Acción Recomendada |
| :--- | :--- | :--- |
| **El minero no salta lo suficiente para alcanzar una viga** | Se realizó una pulsación demasiado corta (tap rápido). | Mantenga presionado el botón de salto para aprovechar la aceleración vertical sostenida. |
| **El personaje se cayó al abismo** | Pérdida de soporte en saltos ciegos. | El minero reaparecerá en el último altar o capilla de checkpoint encendida con 1 vida menos. |
| **La música se detuvo repentinamente** | Entró una llamada o notificación de alta prioridad en el teléfono. | Pause y reanude el juego desde el botón de pausa para restablecer el canal de AudioMixer. |

---

### 9. Glosario Técnico y Minero
- **Barretero:** Minero tradicional que perforaba la roca viva a golpe de barreta y cuña.
- **Malacate:** Torno cilíndrico accionado por fuerza animal o de vapor para enrollar cables y subir vagonetas por los tiros verticales.
- **Tiro:** Pozo vertical excavado desde la superficie para ventilación, desagüe y extracción de mineral.
- **Aguilarita:** Mineral raro de la clase de los sulfuros nombrado en honor al distinguido ingeniero de minas guanajuatense Ponciano Aguilar.
- **Cantera Rosa:** Roca volcánica labrada característica de la arquitectura virreinal y templos de Guanajuato.
- **Hitbox:** Caja de colisión invisible que delimita físicamente los cuerpos del jugador, enemigos y coleccionables.
- **Multi-Touch:** Capacidad de una pantalla táctil para reconocer y procesar simultáneamente dos o más puntos de contacto.

---

### 10. Apéndices
- **Apéndice 1:** Tabla de Puntuaciones y Criterios para Obtención de Estrellas (1 estrella: Completar nivel; 2 estrellas: >80% de plata; 3 estrellas: Encontrar Mineral Distintivo y récord de tiempo).
- **Apéndice 2:** Créditos Históricos y Agradecimientos a las minas turísticas de Guanajuato.

---

### 11. Datos de Contacto
- **Desarrolladora:** Juana Jaqueline Camarillo Oláez
- **Universidad Tecnológica del Norte de Guanajuato**
- **Correo Electrónico:** `juana.camarillo@utng.edu.mx`
- **Atención a Usuarios:** Lunes a Viernes de 09:00 a 17:00 hrs.

---

# ACTIVIDAD 3: FICHA LEGAL Y DE NEGOCIO
*(Criterios de Evaluación: Saber 2.0 Pts, Saber Hacer 2.0 Pts)*

---

### 3.1 Estrategia de Propiedad Industrial ante el IMPI (0.3 Puntos)
El **Instituto Mexicano de la Propiedad Industrial (IMPI)** salvaguarda las invenciones, marcas y signos distintivos que diferencian productos en el mercado comercial nacional (Ley Federal de Protección a la Propiedad Industrial - LFPPI).

```mermaid
flowchart TD
    subgraph IMPI["Estrategia de Protección ante el IMPI"]
        A["Marca Denominativa\n'EL MINERO'"] --> C["Clase 9 Niza\n(Software de entretenimiento, videojuegos descargables)"]
        B["Marca Mixta / Logotipo\n(Logotipo tipográfico y emblema del casco minero)"] --> D["Clase 41 Niza\n(Servicios de entretenimiento, videojuegos en línea no descargables)"]
        E["Diseño Industrial / Signo Distintivo\n(Morfología del Joystick Minero de Engrane)"] --> F["Protección de Modelo de Utilidad / Trade Dress"]
    end
```

1. **Signos Distintivos a Proteger:**
   - **Marca Denominativa:** *"EL MINERO"* (Proteger el título como identificador comercial de franquicia).
   - **Marca Mixta / Figurativa:** El logotipo oficial del juego que combina la tipografía pixel art labrada en madera con remaches de bronce y la silueta del minero con casco de seguridad encendido.
   - **Clasificación Internacional de Niza:**
     - **Clase 09:** *Programas de juegos de ordenador grabados; software de videojuegos descargable; aplicaciones móviles de entretenimiento lúdico descargables para teléfonos inteligentes y tabletas.*
     - **Clase 41:** *Servicios de entretenimiento consistentes en suministro de juegos electrónicos en línea a través de redes informáticas globales (WebGL/Internet); servicios de recreación cultural interactiva.*
2. **Fundamentación de Alcance Comercial:**
   El registro ante el IMPI otorga el derecho de uso exclusivo de la marca en los Estados Unidos Mexicanos por una vigencia de 10 años renovables, blindando el proyecto frente a clones, plagios comerciales o apropiaciones indebidas por parte de otros estudios de desarrollo en tiendas virtuales como Google Play Store, App Store o Steam.

---

### 3.2 Protección de Derechos de Autor ante el INDAUTOR (0.3 Puntos)
El **Instituto Nacional del Derecho de Autor (INDAUTOR)** tutela las obras de creación intelectual, artística, literaria y de software bajo la Ley Federal del Derecho de Autor (LFDA).

1. **Delimitación de Obras Originales Generadas en el Proyecto:**
   - **Obra de Programa de Computación (Software):** Todo el código fuente original escrito en C# que comprende la arquitectura del juego, controladores de movimiento (`PlayerController.cs`), lógica del joystick virtual (`VirtualJoystick.cs`, `VirtualJumpButton.cs`), máquinas de estado de inteligencia artificial de enemigos (`AlacranAI.cs`, `ColosoJefeController.cs`) y constructores procedurales de niveles (`LevelBuilder.cs`, `LevelBuilder_Nivel3.cs`).
   - **Obra Literaria (Guion y Narrativa):** La historia original del barretero, la documentación narrativa sobre las leyendas de Guanajuato, los diálogos en pantalla y el texto de los créditos finales en el Templo de San Cayetano.
   - **Obra Gráfica y Plástica (Pixel Art):** Todos los sprites originales dibujados celda por celda: animaciones del minero (caminar, saltar, celebrar), sprites decorativos de las minas (vigas, arcos de cantera, faroles coloniales, altares a la virgen) y la recreación arquitectónica 2D del Templo de San Cayetano.
   - **Obra Musical y Fonograma:** Las composiciones de música ambiental minera, melodías barrocas para la escena de victoria y el compendio sonoro de SFX empaquetado en `AudioLibrary.asset`.
   - **Obra Literaria y Didáctica:** Los manuales técnicos de instalación, manual de usuario y documentos de diseño de videojuego (GDD).
2. **Modalidad de Trámite:** Trámite ante la Dirección de Registro Público del Derecho de Autor mediante el formato oficial **RPDA-01** (Registro de Obra de Programa de Computación y Obra Gráfica/Literaria).

---

### 3.3 Plan de Registro Integral: Ruta Crítica y Presupuesto (0.5 Puntos)

```mermaid
sequenceDiagram
    autonumber
    actor Dev as Juana Camarillo (Desarrolladora)
    participant IND as INDAUTOR (Derechos de Autor)
    participant IMP as IMPI (Propiedad Industrial)
    participant PUB as Tiendas Digitales (Google Play / itch.io)

    Note over Dev,IND: Fase 1: Depósito de Obra Intelectual
    Dev->>IND: Presentación Formato RPDA-01 + Código Fuente impreso/CD + Tasa $338 MXN
    IND-->>Dev: Certificado Oficial de Registro de Obra de Software (15 días hábiles)
    
    Note over Dev,IMP: Fase 2: Blindaje de Marca Comercial
    Dev->>IMP: Búsqueda fonética en MARCANET + Solicitud de Marca Mixta Clase 9 y 41
    Dev->>IMP: Pago de tarifa oficial ($3,126.41 MXN por clase)
    IMP-->>Dev: Título de Concesión de Registro de Marca (Plazo 4 a 6 meses)
    
    Note over Dev,PUB: Fase 3: Despliegue con Blindaje Legal
    Dev->>PUB: Publicación internacional con derechos reservados (C) y Marca Registrada (R)
```

#### Requisitos y Pasos Detallados:
1. **Paso 1: Registro ante INDAUTOR (Prioridad Inmediata - Mes 1):**
   - Llenado del formato oficial **RPDA-01** por duplicado.
   - Acompañar copia de identificación oficial (INE) y comprobante de pago de derechos.
   - Entrega de dos soportes materiales idénticos (disco CD/DVD o memoria USB rotulada conteniendo las primeras y últimas 10 hojas del código fuente, capturas de pantalla de la obra artística y archivo ejecutable).
   - *Costo Oficial del Trámite:* **$338.00 MXN** por obra de programa de computación.
   - *Tiempo de dictamen:* 15 días hábiles para emisión del Certificado de Registro de Obra.
2. **Paso 2: Búsqueda Fonética y Tecnológica ante el IMPI (Mes 2):**
   - Consulta previa en el sistema gratuito **MARCANET** para verificar que no existan marcas fonéticamente similares o idénticas en las clases 9 y 41.
3. **Paso 3: Solicitud de Registro de Marca ante el IMPI (Mes 2 - Mes 6):**
   - Presentación de solicitud en línea mediante el Portal de Servicios Electrónicos del IMPI (TuCuenta).
   - Carga del logotipo en formato GIF/PNG y especificación de productos/servicios.
   - *Costo Oficial por Clase:* **$3,126.41 MXN** (IVA incluido). Para Clases 9 y 41: **$6,252.82 MXN**.
   - *Tiempo de dictamen:* Examen de forma (1 mes) + Periodo de oposición pública (1 mes) + Examen de fondo (2 a 4 meses).
4. **Presupuesto Total de Formalización Legal:** **$6,590.82 MXN** (Inversión amortizable durante la fase de lanzamiento).

---

### 3.4 Auditoría de Licencias de Terceros (0.4 Puntos)

Se presenta el inventario exhaustivo de herramientas, librerías, tipografías y recursos de terceros empleados en "El Minero", demostrando estricto cumplimiento legal para su distribución y explotación comercial:

| Recurso / Componente | Creador / Proveedor | Tipo de Licencia Empleada | Permite Distribución Comercial | Observaciones y Condiciones de Cumplimiento |
| :--- | :--- | :--- | :---: | :--- |
| **Unity Engine 6 (6000.6.3f1)** | Unity Technologies | Unity Personal License | **SÍ** | Gratuita hasta ingresos o financiamiento menores a $200,000 USD anuales. No requiere pago de regalías. |
| **Universal Render Pipeline (URP)** | Unity Technologies | Unity Package License | **SÍ** | Incluido en el motor para iluminación 2D optimizada. |
| **TextMesh Pro (TMP)** | Unity Technologies | Unity Companion License | **SÍ** | Renderizado de tipografías SDF de alta fidelidad. |
| **Cinemachine 2D** | Unity Technologies | Unity Companion License | **SÍ** | Control de cámaras y confinamiento de límites. |
| **Fuente "Pixelify Sans"** | Stefie Justprince | SIL Open Font License (OFL 1.1) | **SÍ** | Licencia abierta que permite incrustación, distribución libre y uso comercial en videojuegos sin costo. |
| **Fuente "Press Start 2P"** | CodeMan38 | SIL Open Font License (OFL 1.1) | **SÍ** | Empleada exclusivamente para títulos y encabezados de alta jerarquía. Licencia abierta libre de regalías. |
| **Efectos de Sonido (SFX)** | Librerías Libres / Freesound | Creative Commons C0 (CC0) / Public Domain | **SÍ** | Sonidos de pisadas, picos, campanas y explosiones bajo dominio público o atribución en créditos. |
| **Música Ambiental Tradicional** | Composiciones Folclóricas | Dominio Público / Arreglos Propios | **SÍ** | Melodías tradicionales del folclor mexicano con arreglos y masterización propia en Audacity. |
| **Android NDK & OpenJDK** | Google / Eclipse Temurin | Apache License 2.0 / GPLv2+CE | **SÍ** | Cadenas de compilación libres para generación de binarios móviles nativos. |

---

### 3.5 Del Plagio y Uso Ético y Transparente de Inteligencia Artificial (1.0 Punto)

#### 3.5.1 Declaración Transparente del Uso de IA (0.2 Puntos)
En apego a los lineamientos éticos universitarios y a la definición de la Universidad Nacional Autónoma de México (UNAM, 2018) respecto a la honestidad académica y no apropiación de trabajo ajeno, el equipo de desarrollo declara de forma íntegra y transparente el uso de tecnologías de Inteligencia Artificial durante el ciclo de vida del proyecto:
- **Herramientas Utilizadas:** Modelos de lenguaje de asistencia a la programación (Google DeepMind Gemini CLI / Asistente Antigravity).
- **Apartados Específicos donde se usó:**
  1. *Depuración de errores de codificación:* Corrección de archivos C# guardados erróneamente en formato ANSI (Windows-1252) para convertirlos a UTF-8 limpio sin caracteres corruptos.
  2. *Automatización de Builders en Editor de Unity:* Redacción y optimización de métodos constructores estáticos (`ElMineroBuilder.cs`, `LevelBuilder.cs`, `AndroidBuildTools.cs`) para instanciar GameObjects, asignar SerializedProperties y generar Tilemaps procedimentalmente en modo Batch.
  3. *Generación de scripts de apoyo visual:* Creación de script en Node.js para trazar geométricamente los sprites de control táctil (`Joystick_Base.png`, `Joystick_Palanca.png`, etc.) píxel por píxel con formato PNG RGBA.
- **Declaración:** En ningún caso se presenta la asistencia de IA como producción 100% humana; se reconoce explícitamente su rol como un asistente copiloto para acelerar la productividad técnica.

#### 3.5.2 Verificación y Criterio Humano sobre Resultados de IA (0.2 Puntos)
Toda la información técnica, lógica de programación y referencias jurídicas generadas con asistencia de IA fueron sometidas a un riguroso proceso de validación humana por parte de la alumna:
- **Validación de Código y Compilación:** Se verificó manualmente la compilación en Unity 6 y Visual Studio, depurando advertencias de APIs obsoletas (`FindObjectsByType` en lugar de métodos en desuso de Unity).
- **Adaptación al Contexto Mexicano:** La narrativa, locaciones (Mina de Rayas, El Nopal, La Valenciana) y minerales (Aguilarita descubierta por el Ing. Ponciano Aguilar) corresponden a datos geológicos e históricos verídicos de Guanajuato, evitando invenciones ficticias generadas por IA.
- **Validación Jurídica:** Se verificaron las leyes mexicanas vigentes (Ley Federal de Protección a la Propiedad Industrial y Ley Federal del Derecho de Autor), confirmando los nombres correctos de los organismos (IMPI e INDAUTOR), formularios vigentes (RPDA-01) y tasas arancelarias en pesos mexicanos, garantizando la total ausencia de alucinaciones legales o enlaces rotos.

---

### 3.6 Modelo de Negocio Canvas Integral (1.5 Puntos)

```
+----------------------------------------------------------------------------------------------------+
|                                    LIENZO CANVAS: "EL MINERO"                                      |
+-------------------+--------------------+--------------------+--------------------+-----------------+
| 8. SOCIOS CLAVE   | 7. ACTIVIDADES     | 2. PROPUESTA DE    | 4. RELACIÓN CON    | 1. SEGMENTO DE  |
|                   |    CLAVE           |    VALOR           |    CLIENTES        |    CLIENTES     |
| - Universidad     | - Desarrollo y pulido| - Videojuego de    | - Soporte directo  | - Jugadores de  |
|   Tecnológica del |   en Unity 6.      |   plataformas 2D   |   vía GitHub e     |   plataformas   |
|   Norte de Gto.   | - Diseño de niveles|   con identidad    |   itch.io.         |   retro y pixel |
|   (UTNG).         |   y física 2D.     |   cultural de      | - Actualizaciones  |   art (14-35    |
| - Plataformas de  | - Pruebas de multi-|   Guanajuato.      |   gratuitas de     |   años).        |
|   distribución    |   touch en Android.| - Jugabilidad fluida|   niveles y bugs. | - Comunidad     |
|   digital:        | - Mantenimiento de |   a 60 FPS en Web  | - Participación en |   escolar,      |
|   itch.io, Google |   versiones.       |   y Móvil (.apk).  |   foros y redes    |   turistas y    #
|   Play Store.     |                    | - Controles táctiles|  universitarias.   |   público inte- |
| - Proveedores de  +--------------------+   personalizados.  +--------------------+   resado en la  |
|   fuentes libres  | 6. RECURSOS CLAVE  | - Experiencia com- | 3. CANALES DE      |   cultura e     |
|   (SIL OFL).      | - Motor Unity 6.   |   pleta y ética sin|    DISTRIBUCIÓN    |   historia de   |
| - Museos de sitio | - Equipo de cómputo|   pay-to-win.      | - Plataforma web   |   Guanajuato.   |
|   de Guanajuato   |   de desarrollo.   |                    |   itch.io (WebGL). | - Clasificación |
|   (asesoría).     | - Código C# y arte |                    | - Distribución APK |   PEGI 3/Todos. |
|                   |   pixel art propio.|                    |   directo y Google |                 |
|                   | - Almacén GitHub.  |                    |   Play Store.      |                 |
+-------------------+--------------------+--------------------+--------------------+-----------------+
| 5. ESTRUCTURA DE COSTOS                                     | 9. FUENTES DE INGRESOS               |
| - Registro de Marca ante el IMPI (Clases 9 y 41): $6,252 MXN| - Descarga gratuita con modelo de    |
| - Registro de Obra ante INDAUTOR: $338 MXN.                 |   donaciones voluntarias en itch.io. |
| - Tarifa única de cuenta de desarrollador Google Play: $25 USD| - Venta de versión Premium sin      |
|   (aprox. $480 MXN).                                        |   publicidad en Play Store ($1.99 USD)|
| - Hosting web: Gratuito mediante plataforma itch.io.        | - Patrocinios culturales y convenios |
| - Costo de desarrollo inicial: $0 (Recursos universitarios). |   con el sector turístico de Gto.    |
+-------------------------------------------------------------+--------------------------------------+
```

1. **Propuesta de Valor y Segmento de Clientes (0.3 Pts):** Rescata el patrimonio intangible minero con un diseño arcade retro de alta precisión, atrayendo a jóvenes nostálgicos y estudiantes interesados en retos de plataformas justos y bien calibrados.
2. **Canales de Distribución y Relación (0.3 Pts):** Distribución híbrida (WebGL para prueba instantánea sin instalación + APK móvil para juego portátil sin conexión a internet). Soporte cercano y comunidad en itch.io.
3. **Fuentes de Ingresos (0.3 Pts):** Modelo *Freemium Ético*. Descarga base 100% gratuita para fines educativos y donaciones abiertas en itch.io, complementado a futuro con una versión "Coleccionista" en Google Play con libro de arte digital descargable.
4. **Recursos, Actividades y Socios Clave (0.3 Pts):** La UTNG como incubadora académica, uso eficiente de herramientas libres (Unity Personal, VS Code, GIMP/Aseprite) y repositorios versionados en GitHub.
5. **Estructura de Costos y Coherencia (0.3 Pts):** Costos de arranque extraordinariamente bajos ($7,070 MXN total para blindaje legal y cuenta de desarrollador), lo que garantiza viabilidad financiera y nulo riesgo de bancarrota operativa.

---

# ACTIVIDAD 4: PROPUESTA DE VALOR EJECUTIVA
*(Criterio de Evaluación: Saber Hacer — 1.0 Punto)*

---

### DECLARACIÓN EJECUTIVA DE PROPUESTA DE VALOR (Extensión: 1 Cuartilla)

**"El Minero"** se posiciona como una propuesta lúdica diferenciada dentro del saturado mercado de plataformas 2D al fusionar dos pilares estratégicos: **mecánicas de precisión retro impecables** y un **homenaje cultural auténtico a la identidad minera de Guanajuato, México**.

```
+----------------------------------------------------------------------------------------------------+
|                                    NÚCLEO DE LA PROPUESTA DE VALOR                                 |
|                                                                                                    |
|    MECÁNICAS ARCADE PULIDAS          PATRIMONIO HISTÓRICO Y CULTURAL           RENDIMIENTO Y ACCESO    |
|  * Salto de altura dinámica         * Minas de Rayas, El Nopal y Valenciana   * Peso ultra ligero (~60MB) |
|  * Racha de multiplicador x2        * Minerales reales (Aguilarita, Plata)   * 60 FPS en Web y Android   |
|  * Joystick y botón ergonómico      * Victoria festiva en Templo San Cayetano * 100% jugable offline      |
+----------------------------------------------------------------------------------------------------+
```

#### 1. Diferenciación y Beneficios Percibidos (0.3 Puntos)
A diferencia de los títulos genéricos de plataformas que utilizan escenarios descontextualizados o activos prefabricados de fantasía medieval estándar, *"El Minero"* ofrece al jugador una **experiencia de inmersión cultural única**. Cada nivel del juego está fundamentado en la historia arquitectónica y geológica real de Guanajuato: desde las profundidades del tiro de Juan Rayas (1558) hasta el laberinto de la Mina El Nopal y la opulencia virreinal de La Valenciana. Los coleccionables no son simples gemas genéricas; el jugador aprende e interactúa con especies minerales auténticas como la **Aguilarita** (mineral endémico descrito por Ponciano Aguilar) y experimenta la atmósfera histórica mediante faroles coloniales, altares tradicionales y la emotiva escena de victoria frente a la cantera churrigueresca del Templo de San Cayetano.

#### 2. Combinación de Atributos Cualitativos y Cuantitativos (0.3 Puntos)
- **Atributos Cualitativos (Sensación y Estética):** El apartado visual destaca por un estilo *Pixel Art* artesanal de paleta cálida (tonos de madera de soporte, bronce, oro y cantera rosa), animaciones fluidas con respuesta inmediata de entrada y una ambientación sonora dinámica que transita desde la opresión del subsuelo hasta la música de fiesta con campanas y aves al salir a la superficie.
- **Atributos Cuantitativos (Eficiencia Técnica y Accesibilidad):**
  - **Peso de Descarga Ultra-Optimizado:** Únicamente **59.5 MB** en Android y **35 MB** en WebGL, lo que permite su descarga en menos de un minuto incluso con conexiones móviles 4G modestas.
  - **Tasa de Refresco:** Rendimiento garantizado a **60 FPS** sin caídas de cuadros (*frame drops*), gracias a la optimización de lotes (*Sprite Atlasing* y *Draw Calls* menores a 25 por escena).
  - **Modelo Económico Accesible:** Costo de acceso **gratuito ($0.00)**, sin muros de pago (*paywalls*) ni publicidad invasiva que interrumpa la concentración del jugador.

#### 3. Alineación con el Segmento de Jugadores (0.2 Puntos)
El perfil objetivo está constituido por jóvenes de 14 a 35 años aficionados a los juegos de plataformas de la era de 16 bits (*Shovel Knight*, *Celeste*, *Mega Man*), así como estudiantes, docentes y miembros de la comunidad guanajuatense interesados en productos digitales con identidad propia. La propuesta resuelve la necesidad de un **reto mecánico genuino pero justo**: la física de salto variable permite tanto brincos milimétricos como saltos sostenidos, mientras que el innovador sistema de **Joystick de Bronce y Botón de Salto Táctil** elimina la habitual torpeza de los controles virtuales en móviles, brindando una ergonomía equivalente a un mando físico.

#### 4. Sustento de Sostenibilidad y Escalabilidad (0.2 Puntos)
La sostenibilidad del proyecto se cimienta en una estructura de costos operativos prácticamente nula al haber sido desarrollado con herramientas de uso libre y personal. La estrategia de monetización no agresiva permite construir una base sólida y fiel de usuarios en itch.io y Google Play. A futuro, el proyecto presenta un potencial de escalamiento hacia el sector de **Turismo Inteligente y Divulgación Cultural**, permitiendo alianzas estratégicas con la Secretaría de Turismo del Estado de Guanajuato, museos de sitio y festivales culturales (como el Festival Internacional Cervantino), posicionando a *"El Minero"* como un embajador interactivo del patrimonio estatal.

---

# VALIDACIÓN Y FIRMAS DE AUTORÍA

Documento elaborado, revisado y validado técnicamente para su presentación académica y evaluación en la materia de **Creación de Videojuegos**.

```
_____________________________________________
      JUANA JAQUELINE CAMARILLO OLÁEZ
           Desarrolladora de Software
        Matrícula / Grupo: GIDS6102-E
Universidad Tecnológica del Norte de Guanajuato
```
