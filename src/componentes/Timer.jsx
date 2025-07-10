import React, { useState, useRef, useEffect } from 'react';

function Timer() {
  // Estado para controlar los segundos transcurridos
  const [seconds, setSeconds] = useState(0);
  // Estado para saber si el temporizador está corriendo
  const [running, setRunning] = useState(false);
  // useRef para guardar el ID del intervalo sin provocar re-render
  const intervalRef = useRef(null);

  useEffect(() => {
    // Si running es true, inicia el intervalo y guarda el ID en intervalRef
    if (running) {
      intervalRef.current = setInterval(() => {
        setSeconds((prev) => prev + 1);
      }, 1000);
    } else if (intervalRef.current) {
      // Si running es false, limpia el intervalo
      clearInterval(intervalRef.current);
      intervalRef.current = null;
    }
    // Limpia el intervalo al desmontar o cambiar running
    return () => {
      if (intervalRef.current) clearInterval(intervalRef.current);
    };
  }, [running]);

  // Inicia el temporizador
  const handleStart = () => setRunning(true);
  // Pausa el temporizador
  const handlePause = () => setRunning(false);
  // Reinicia el temporizador y los segundos
  const handleReset = () => {
    setRunning(false);
    setSeconds(0);
  };

  return (
    <div style={{ margin: '2rem auto', maxWidth: 400, padding: 20, border: '1px solid #ccc', borderRadius: 8 }}>
      <h2>Temporizador</h2>
      {/* Muestra los segundos transcurridos */}
      <div style={{ fontSize: 32, margin: '1rem 0' }}>{seconds} s</div>
      <button onClick={handleStart} disabled={running} style={{ marginRight: 8 }}>Iniciar</button>
      <button onClick={handlePause} disabled={!running} style={{ marginRight: 8 }}>Pausar</button>
      <button onClick={handleReset}>Reiniciar</button>
    </div>
  );
}

export default Timer;
