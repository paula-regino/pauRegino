import React, { useState } from 'react';
import VisitorForm from './VisitorForm';

function Reception() {
  const [visitors, setVisitors] = useState([]);

  const handleAddVisitor = (name) => {
    if (name.trim() !== '') {
      setVisitors([...visitors, name]);
    }
  };

  return (
    <div style={{ margin: '2rem auto', maxWidth: 400, padding: 20, border: '1px solid #ccc', borderRadius: 8 }}>
      <h2>Registro de Visitantes</h2>
      <VisitorForm onAddVisitor={handleAddVisitor} />
      <h3>Visitantes Registrados:</h3>
      <ul>
        {visitors.map((visitor, idx) => (
          <li key={idx}>{visitor}</li>
        ))}
      </ul>
    </div>
  );
}

export default Reception;
