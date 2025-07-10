import React from 'react';
import { Navbar } from './componentes/navbar.jsx';
import { Carrusel } from './componentes/carrusel.jsx';
import { Home } from './componentes/home.jsx';
import { Footer } from './componentes/footer.jsx';
import Reception from './componentes/Reception.jsx';
import Timer from './componentes/Timer.jsx';
import MultiCounter from './componentes/MultiCounter.jsx';

function App() {
  return (
    <div>
      <Navbar />
      <Carrusel />
      <Home />
      <Reception />
      <Timer />
      <MultiCounter />
      <Footer />
    </div>
  );
}

export default App;