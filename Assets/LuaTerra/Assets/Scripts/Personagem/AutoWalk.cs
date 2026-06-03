using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class AutoWalk : MonoBehaviour
{
    public CharacterController controller;
  
    public float gravity = -1.8f;
    public float constantSpeedZ = 2f; // Velocidade constante na direção Z.

    // Start is called before the first frame update
    void Start()
    {
        controller = GetComponent<CharacterController>();
    }

    // Update is called once per frame
    void Update()
    {
        // Defina a velocidade Z constante.
        float constantMoveZ = constantSpeedZ * Time.deltaTime;

        // Movimente o jogador apenas na direção Z.
        Vector3 move = new Vector3(0, 0, constantMoveZ);

        // Aplica a gravidade manualmente.
        if (!controller.isGrounded)
        {
            move.y += gravity * Time.deltaTime;
        }

        controller.Move(move);
    }
}
