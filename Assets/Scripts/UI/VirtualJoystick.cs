using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;
using ElMinero.Jugador;

namespace ElMinero.UI
{
    /// <summary>
    /// Joystick virtual táctil para movimiento analógico/digital del personaje.
    /// Funciona en pantallas táctiles y en el Editor de Unity mediante clic y arrastre del ratón.
    /// Comunica directamente el valor horizontal (-1 a 1) al PlayerInputHandler.
    /// </summary>
    public class VirtualJoystick : MonoBehaviour, IPointerDownHandler, IDragHandler, IPointerUpHandler
    {
        [Header("Referencias UI")]
        [Tooltip("RectTransform de la base del joystick.")]
        [SerializeField] private RectTransform baseRect;

        [Tooltip("RectTransform de la palanca/pomo móvil.")]
        [SerializeField] private RectTransform handleRect;

        [Header("Configuración de Control")]
        [Tooltip("Rango máximo de desplazamiento de la palanca en píxeles del Canvas.")]
        [SerializeField] private float movementRange = 75f;

        [Tooltip("Zona muerta mínima para registrar movimiento.")]
        [Range(0f, 0.5f)]
        [SerializeField] private float deadzone = 0.12f;

        [Header("Entrada del Jugador")]
        [SerializeField] private PlayerInputHandler inputHandler;

        private Canvas parentCanvas;
        private Camera targetCamera;
        private Vector2 currentInput = Vector2.zero;

        public float Horizontal => currentInput.x;
        public float Vertical => currentInput.y;

        private void Awake()
        {
            if (baseRect == null)
                baseRect = GetComponent<RectTransform>();

            parentCanvas = GetComponentInParent<Canvas>();
            if (parentCanvas != null && parentCanvas.renderMode != RenderMode.ScreenSpaceOverlay)
            {
                targetCamera = parentCanvas.worldCamera;
            }

            if (inputHandler == null)
            {
                FindInputHandler();
            }
        }

        private void Start()
        {
            if (inputHandler == null)
            {
                FindInputHandler();
            }
        }

        public void SetInputHandler(PlayerInputHandler handler)
        {
            inputHandler = handler;
        }

        private void FindInputHandler()
        {
            inputHandler = UnityEngine.Object.FindAnyObjectByType<PlayerInputHandler>();
        }

        public void OnPointerDown(PointerEventData eventData)
        {
            OnDrag(eventData);
        }

        public void OnDrag(PointerEventData eventData)
        {
            if (baseRect == null || handleRect == null) return;

            Vector2 localPoint;
            if (RectTransformUtility.ScreenPointToLocalPointInRectangle(baseRect, eventData.position, targetCamera, out localPoint))
            {
                // Limitar el desplazamiento al radio máximo
                Vector2 clamped = Vector2.ClampMagnitude(localPoint, movementRange);
                handleRect.anchoredPosition = clamped;

                // Calcular entrada normalizada (-1 a 1)
                Vector2 rawInput = clamped / movementRange;

                // Aplicar zona muerta
                float mag = rawInput.magnitude;
                if (mag > deadzone)
                {
                    // Remapear suavemente de deadzone a 1
                    float normalizedMag = (mag - deadzone) / (1f - deadzone);
                    currentInput = rawInput.normalized * normalizedMag;
                }
                else
                {
                    currentInput = Vector2.zero;
                }

                EnviarEntrada();
            }
        }

        public void OnPointerUp(PointerEventData eventData)
        {
            currentInput = Vector2.zero;
            if (handleRect != null)
            {
                handleRect.anchoredPosition = Vector2.zero;
            }

            EnviarEntrada();
        }

        private void EnviarEntrada()
        {
            if (inputHandler == null)
            {
                FindInputHandler();
                if (inputHandler == null) return;
            }

            // Pasar el valor horizontal al InputHandler (-1f a 1f)
            inputHandler.SetMoveInput(currentInput.x);
        }

        private void OnDisable()
        {
            currentInput = Vector2.zero;
            if (handleRect != null)
            {
                handleRect.anchoredPosition = Vector2.zero;
            }

            if (inputHandler != null)
            {
                inputHandler.SetMoveInput(0f);
            }
        }
    }
}
