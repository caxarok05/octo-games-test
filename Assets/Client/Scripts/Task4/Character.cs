using UnityEngine;

namespace Client.Scripts.Task4
{
    public class Character : MonoBehaviour
    {
        [SerializeField] private float _value;

        public float Value => _value;
    }
}