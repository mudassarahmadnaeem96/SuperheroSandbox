using UnityEngine;

namespace Superhero.Powers
{
    public sealed class FlightPower : Power
    {
        [Header("Flight")]
        [SerializeField] private float flightSpeed = 15f;
        [SerializeField] private float verticalSpeed = 10f;

        public float FlightSpeed => flightSpeed;
        public float VerticalSpeed => verticalSpeed;
    }
}