using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;
using ElMinero.Jugador;

namespace ElMinero.UI
{
    /// <summary>
    /// Botón táctil virtual para saltar.
    /// Soporta eventos PointerDown y PointerUp para permitir tanto saltos cortos (tap)
    /// como saltos altos sostenidos (hold), comunicándose directamente con PlayerInputHandler.
    /// Incluye respuesta visual al tacto (cambio de sprite y ligera contracción).
    /// </summary>
    public class VirtualJumpButton : MonoBehaviour, IPointerDownHandler, IPointerUpHandler, IPointerExitHandler
    {
        [Header("Referencias Visuales")]
        [SerializeField] private Image buttonImage;
        [SerializeField] private Sprite normalSprite;
        [SerializeField] private Sprite pressedSprite;

        [Header("Efecto de Pulsación")]
        [SerializeField] private float pressedScale = 0.92f;

        [Header("Entrada del Jugador")]
        [SerializeField] private PlayerInputHandler inputHandler;

        private Vector3 originalScale;
        private bool isPressed = false;

        private void Awake()
        {
            if (buttonImage == null)
                buttonImage = GetComponent<Image>();

            originalScale = transform.localScale;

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

        public void ConfigurarSprites(Sprite normal, Sprite presionado)
        {
            normalSprite = normal;
            pressedSprite = presionado;
            if (buttonImage != null && normalSprite != null)
            {
                buttonImage.sprite = normalSprite;
            }
        }

        private void FindInputHandler()
        {
            inputHandler = UnityEngine.Object.FindAnyObjectByType<PlayerInputHandler>();
        }

        public void OnPointerDown(PointerEventData eventData)
        {
            isPressed = true;

            // Retroalimentación visual
            if (pressedSprite != null && buttonImage != null)
            {
                buttonImage.sprite = pressedSprite;
            }
            transform.localScale = originalScale * pressedScale;

            // Notificar al InputHandler
            if (inputHandler == null) FindInputHandler();
            if (inputHandler != null)
            {
                inputHandler.OnJumpButtonDown();
            }
        }

        public void OnPointerUp(PointerEventData eventData)
        {
            if (!isPressed) return;
            isPressed = false;

            RestaurarEstadoVisual();

            if (inputHandler == null) FindInputHandler();
            if (inputHandler != null)
            {
                inputHandler.OnJumpButtonUp();
            }
        }

        public void OnPointerExit(PointerEventData eventData)
        {
            if (isPressed)
            {
                isPressed = false;
                RestaurarEstadoVisual();

                if (inputHandler == null) FindInputHandler();
                if (inputHandler != null)
                {
                    inputHandler.OnJumpButtonUp();
                }
            }
        }

        private void RestaurarEstadoVisual()
        {
            if (normalSprite != null && buttonImage != null)
            {
                buttonImage.sprite = normalSprite;
            }
            transform.localScale = originalScale;
        }

        private void OnDisable()
        {
            if (isPressed)
            {
                isPressed = false;
                RestaurarEstadoVisual();
                if (inputHandler != null)
                {
                    inputHandler.OnJumpButtonUp();
                }
            }
        }
    }
}
