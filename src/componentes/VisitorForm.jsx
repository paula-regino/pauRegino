import React, { useState } from 'react';

function VisitorForm({ onAddVisitor }) {
  const [name, setName] = useState('');

  const handleSubmit = (e) => {
    e.preventDefault();
    onAddVisitor(name);
    setName('');
  };

  return (
    <form className="visitor-form" onSubmit={handleSubmit}>
      <input
        type="text"
        placeholder="Nombre del visitante"
        value={name}
        onChange={(e) => setName(e.target.value)}
        required
        className="visitor-input"
      />
      <button type="submit" className="visitor-button">
        Agregar
      </button>
    </form>
  );
}

export default VisitorForm;
