import React from 'react';
import 'bootstrap/dist/css/bootstrap.min.css';

export function Footer() {
    return (
        <footer className="bg-body- tertiary mt-5 py-4 border-top">
            <div className="contrainer-fluid">
                <div className="row">
                    <div className="col-md-4 mb-4 mb-md-0">
                        <h5 className="fw-bold text-success"> Petalos Bloom</h5>
                        <p className="text-muted">
                            Creamos ramos especiales para cada momento importante de tu vida. 
                            Flores frescas, entrega rapid y amor en cada detalle.
                        </p>
                    </div>
                    <div className="col-md-2 mb-4 mb-md-0">
                        <h5 className="fw-bold"> Productos </h5>
                        <ul className="list-unstyled">
                            <li><a href="#" className="text-decoration-none text-muted"> Ramos </a></li>
                            <li><a href="#" className="text-decoration-none text-muted"> Ocasiones </a></li>
                            <li><a href="#" className="text-decoration-none text-muted"> Complementos </a></li>
                        </ul>
                    </div>
                    <div className="col-md-3 mb-4 mb-md-0">
                        <h5 className="fw-bold">Contacto</h5>
                        <ul className="list-unstyled">
                            <li className="text-muted">Email: infor@petalobloom.com</li>
                            <li className="text-muted">Telefono: +57 304 123 4567</li>
                            <li className="text-muted">Medellin, Colombia</li>
                            <li className="text-muted">lun-dom: 8:00AM - 8:00PM</li>
                        </ul>
                    </div>
                    <div className="col-md-3">
                        <h5 className="fw-bold">Siguenos</h5>
                        <div className="d-flex gap-3 mb-3">
                            <a href="#" className="text-decoration-none text-muted"> Facebook</a>
                            <a href="#" className="text-decoration-none text-muted"> Instagram</a>
                            <a href="#" className="text-decoration-none text-muted"> Twitter</a>
                        </div>
                        <div className="text-center pt-3 text-muted">
                        <small>© 2025 Pétalo Bloom. Todos los derechos reservados. Hecho con 💚 en Medellín</small>
                        </div>
                    </div>
                </div>
            </div>
        </footer>
    );
}