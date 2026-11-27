using UnityEngine;
using UnityEngine.UI;
using ElMinero.Jugador;

namespace ElMinero.UI
{
    /// <summary>
    /// Gestiona el contenedor maestro de controles táctiles en pantalla para móviles y pruebas en Editor.
    /// Contiene el joystick virtual para movimiento y el botón táctil de salto con diseño temático de mina.
    /// Se activa automáticamente en dispositivos móviles o si se activa forceShowInEditor para pruebas en PC.
    /// </summary>
    public class TouchControls : MonoBehaviour
    {
        [Header("Configuración")]
        [Tooltip("Si es verdadero, fuerza la visibilidad de los controles táctiles en el Editor de Unity para pruebas.")]
        [SerializeField] private bool forceShowInEditor = true;

        [Header("Componentes Virtuales")]
        [SerializeField] private VirtualJoystick virtualJoystick;
        [SerializeField] private VirtualJumpButton virtualJumpButton;

        private PlayerInputHandler inputHandler;
        private bool movingLeft = false;
        private bool movingRight = false;

        public bool ForceShowInEditor
        {
            get => forceShowInEditor;
            set
            {
                forceShowInEditor = value;
                ActualizarVisibilidad();
            }
        }

        private void Awake()
        {
            ActualizarVisibilidad();
            FindInputHandler();
            VincularComponentes();
        }

        private void Start()
        {
            if (inputHandler == null)
            {
                FindInputHandler();
                VincularComponentes();
            }
        }

        public void ActualizarVisibilidad()
        {
            bool visible = Application.isMobilePlatform || (Application.isEditor && forceShowInEditor);
            gameObject.SetActive(visible);
        }

        private void FindInputHandler()
        {
            inputHandler = UnityEngine.Object.FindAnyObjectByType<PlayerInputHandler>();
        }

        public void SetInputHandler(PlayerInputHandler handler)
        {
            inputHandler = handler;
            VincularComponentes();
        }

        private void VincularComponentes()
        {
            if (virtualJoystick == null)
                virtualJoystick = GetComponentInChildren<VirtualJoystick>(true);

            if (virtualJumpButton == null)
                virtualJumpButton = GetComponentInChildren<VirtualJumpButton>(true);

            if (inputHandler != null)
            {
                if (virtualJoystick != null) virtualJoystick.SetInputHandler(inputHandler);
                if (virtualJumpButton != null) virtualJumpButton.SetInputHandler(inputHandler);
            }
        }

        // ====================================================================
        // MÉTODOS LEGACY (compatibilidad)
        // ====================================================================
        public void OnLeftDown()
        {
            movingLeft = true;
            UpdateMoveInput();
        }

        public void OnLeftUp()
        {
            movingLeft = false;
            UpdateMoveInput();
        }

        public void OnRightDown()
        {
            movingRight = true;
            UpdateMoveInput();
        }

        public void OnRightUp()
        {
            movingRight = false;
            UpdateMoveInput();
        }

        public void OnJumpDown()
        {
            if (inputHandler != null) inputHandler.OnJumpButtonDown();
        }

        public void OnJumpUp()
        {
            if (inputHandler != null) inputHandler.OnJumpButtonUp();
        }

        private void UpdateMoveInput()
        {
            if (inputHandler == null)
            {
                FindInputHandler();
                if (inputHandler == null) return;
            }

            float move = 0f;
            if (movingLeft) move -= 1f;
            if (movingRight) move += 1f;

            inputHandler.SetMoveInput(move);
        }
    }
}
