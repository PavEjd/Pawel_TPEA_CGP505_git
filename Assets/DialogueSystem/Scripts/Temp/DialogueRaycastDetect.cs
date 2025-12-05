using UnityEngine;
namespace DS.Inputs
{
    using Read;
    public class DialogueRaycastDetect : MonoBehaviour
    {
        private DSystemReadDialogue r;
        public float range;
        public Camera MainCamera;
        public RaycastHit rayHit;
        public Canvas mainCanvas = null;
        public void PlayerInput()
        {
            if (Input.GetKeyDown(KeyCode.E)&& mainCanvas.enabled==false)
            {
                CheckRaycast();
               // r.Testtt();
            }
            if (Input.GetKeyDown(KeyCode.Tab)&& mainCanvas.enabled==true)
            {
                CanvasStatus(false);
            }
        }
        private void CanvasStatus(bool status)
        {
            mainCanvas.enabled = status;
        }
        void CheckRaycast()
        {
            if (Physics.Raycast(MainCamera.transform.position, MainCamera.transform.forward, out rayHit, range))
            {
                if (rayHit.collider.CompareTag("DialogueInteractable"))
                {
                    Debug.Log("Hit");
                    CanvasStatus(true);
                }
            }
        }
        void Update()
        {
            PlayerInput();
        }
    }
}
