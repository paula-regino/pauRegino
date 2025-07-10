import React, { useReducer } from 'react';

// Estado inicial con dos contadores
const initialState = {
  counterA: 0,
  counterB: 0,
};

// Reducer para manejar las acciones
function reducer(state, action) {
  switch (action.type) {
    case 'incrementA':
      return { ...state, counterA: state.counterA + 1 };
    case 'decrementA':
      return { ...state, counterA: state.counterA - 1 };
    case 'incrementB':
      return { ...state, counterB: state.counterB + 1 };
    case 'decrementB':
      return { ...state, counterB: state.counterB - 1 };
    case 'reset':
      return initialState;
    default:
      return state;
  }
}

function MultiCounter() {
  const [state, dispatch] = useReducer(reducer, initialState);

  return (
    <div style={{ margin: '2rem auto', maxWidth: 400, padding: 20, border: '1px solid #ccc', borderRadius: 8 }}>
      <h2>Contador Múltiple</h2>
      <div style={{ marginBottom: 16 }}>
        <strong>Contador A:</strong> {state.counterA}
        <div>
          <button onClick={() => dispatch({ type: 'incrementA' })}>+</button>
          <button onClick={() => dispatch({ type: 'decrementA' })}>-</button>
        </div>
      </div>
      <div style={{ marginBottom: 16 }}>
        <strong>Contador B:</strong> {state.counterB}
        <div>
          <button onClick={() => dispatch({ type: 'incrementB' })}>+</button>
          <button onClick={() => dispatch({ type: 'decrementB' })}>-</button>
        </div>
      </div>
      <button onClick={() => dispatch({ type: 'reset' })} style={{ background: '#dc3545', color: 'white', padding: '8px 16px', border: 'none', borderRadius: 4 }}>
        Resetear ambos
      </button>
    </div>
  );
}

export default MultiCounter;
