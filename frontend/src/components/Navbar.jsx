import React from 'react';
import { GraduationCap, UserPlus } from 'lucide-react';

export default function Navbar({ alAbrirModalCrear }) {
  return (
    <header className="navbar-header">
      <div className="navbar-container">
        <div className="brand-wrapper">
          <div className="brand-icon-box">
            <GraduationCap className="brand-icon" size={28} />
          </div>
          <div className="brand-text">
            <h1 className="brand-title">Gestión Académica Universitaria</h1>
            <p className="brand-subtitle">Arquitectura Hexagonal &middot; .NET 8 &middot; EF Core &middot; MySQL</p>
          </div>
        </div>

        <div className="navbar-actions">
          <button
            onClick={alAbrirModalCrear}
            className="btn btn-primary btn-with-icon"
            id="btn-registrar-estudiante"
          >
            <UserPlus size={18} />
            <span>Registrar Estudiante</span>
          </button>
        </div>
      </div>
    </header>
  );
}
