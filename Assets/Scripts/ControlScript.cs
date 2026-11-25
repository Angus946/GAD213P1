using rayzngames;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

namespace rayzngames
{
    public class ControlScript : MonoBehaviour
    {
        BicycleVehicle bicycle;
        public bool controllingBike;

        public InputActionReference move;
        private Vector2 _moveInput;

        public InputActionReference Quit;
        public InputActionReference Reset;

        // Start is called once before the first execution of Update after the MonoBehaviour is created
        void Awake()
        {
            Debug.Log(this + "exists");
            bicycle = GetComponent<BicycleVehicle>();
        }
        // Update is called once per frame
        void Update()
        {
            _moveInput = move.action.ReadValue<Vector2>();
            bicycle.verticalInput = _moveInput.y;
            bicycle.horizontalInput = _moveInput.x;

            if (Input.GetKey(KeyCode.Escape))
            {
                Application.Quit();
            }


            //Debug.Log("Space Pressed");
            BrakingInput();



            //Debug.Log(Input.GetAxis("Vertical"));

            //Extending functionality 
            bicycle.InControl(controllingBike);

            if (controllingBike)
            {
                //Constrains the Z rotation of the bike, when onground, and releases it when airborne.
                bicycle.ConstrainRotation(bicycle.OnGround());
            }
            else
            {
                bicycle.ConstrainRotation(false);
            }

            /*
            //Detach controls
            if (bicycle.OnGround() == false) { controllingBike = false; }

            //Landing Controls (Land Pressing E)
            if (Input.GetKey(KeyCode.E)) { controllingBike = true; }
            bicycle.InControl(controllingBike);   
            */
        }
        void BrakingInput()
        {
            if (Input.GetKeyDown(KeyCode.Space))
            {
                Debug.Log("Is Breaking");
                bicycle.braking = true;
            }
            if (Input.GetKeyUp(KeyCode.Space))
            {
                bicycle.braking = false;
            }

        }

        void AccelerateInput()
        {

        }
        private void OnEnable()
        {
            Quit.action.started += QuitFunc;
            Reset.action.started += ResetFunc;
        }

        void OnDisable()
        {
            Quit.action.started -= QuitFunc;
            Reset.action.started -= ResetFunc;
        }
        
        void QuitFunc(InputAction.CallbackContext obj)
        {
            Application.Quit();
        }

        void ResetFunc(InputAction.CallbackContext obj)
        {
            float activeScene;
            activeScene = SceneManager.GetActiveScene().buildIndex;
            SceneManager.LoadScene((int)activeScene);
        }

    }
}

