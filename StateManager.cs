using System;
using System.Collections.Generic;
using UnityEngine;

namespace Hilam
{
    public class StateManager<T> where T : MonoBehaviour
    {
        private T _owner;
        private State<T> _currentState;

        private readonly Dictionary<Type, State<T>> _stateDictionary = new();

        public StateManager(T owner)
        {
            _owner = owner;
        }

        public void OnStateUpdate() => _currentState?.OnStateUpdate();
        public void OnStateFixedUpdate() => _currentState?.OnStateFixedUpdate();
        public void OnStateLateUpdate() => _currentState?.OnStateLateUpdate();
        public void OnStateCollideEnter(Collision collision) => _currentState?.OnStateCollideEnter(collision);
        public void OnStateTriggerEnter(Collider other) => _currentState?.OnStateTriggerEnter(other);
        public void OnStateTriggerExit(Collider other) => _currentState?.OnStateTriggerExit(other);

        public U ChangeState<U>() where U : State<T>, new()
        {
            State<T> wantedState;

            if (_stateDictionary.ContainsKey(typeof(U)))
            {
                wantedState = _stateDictionary[typeof(U)];
            }
            else
            {
                wantedState = new U();
                wantedState.Initialize(_owner);
                _stateDictionary.Add(typeof(U), wantedState);
            }

            if (_currentState == wantedState && !_currentState.IsRepeatable)
                return _currentState as U;

            _currentState?.OnStateExit();
            _currentState = wantedState;
            _currentState.OnStateStart();

            return _currentState as U;
        }

        public bool IsState<U>() where U : State<T>
        {
            return _currentState == (_stateDictionary.ContainsKey(typeof(U))
                ? _stateDictionary[typeof(U)]
                : null);
        }

        public void ClearStates()
        {
            _stateDictionary.Clear();
        }
    }

    public abstract class State<T> where T : MonoBehaviour
    {
        protected T Owner;
        public bool IsRepeatable = false;

        public virtual void Initialize(T owner)
        {
            Owner = owner;
        }

        public virtual void OnStateStart()
        {
        }

        public virtual void OnStateUpdate()
        {
        }

        public virtual void OnStateFixedUpdate()
        {
        }

        public virtual void OnStateLateUpdate()
        {
        }

        public virtual void OnStateExit()
        {
        }

        public virtual void OnStateCollideEnter(Collision collision)
        {
        }

        public virtual void OnStateTriggerEnter(Collider collision)
        {
        }

        public virtual void OnStateTriggerExit(Collider collision)
        {
        }
    }
}