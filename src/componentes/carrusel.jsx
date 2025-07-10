import React from 'react';
import 'bootstrap/dist/js/bootstrap.bundle.min.js';
import florport1 from '../assets/florport1.webp';
import florport2 from '../assets/florport2.jpg';
import florport3 from '../assets/florport3.jpg';
import florport4 from '../assets/florport4.webp';
import '../App.css';

export function Carrusel() {
    return (
        <div id='carouselExampleCaptions' className='carousel slide' data-bs-ride='carousel'>
            <div className='carousel-inner'>
                <div className='carousel-item active'>
                    <img src={florport1} className='d-block w-100' alt='florport1' />
                </div>
                <div className='carousel-item'>
                    <img src={florport2} className='d-block w-100' alt='florport2'/>
                </div>
                <div className='carousel-item'>
                    <img src={florport3} className='d-block w-100' alt='florport3'/>
                </div>
                <div className='carousel-item'>
                    <img src={florport4} className='d-block w-100' alt='florport4'/>
                </div>
            </div>
            <button className='carousel-control-prev' type='button' data-bs-target='#carouselExampleCaptions' data-bs-slide='prev'>
                <span className='carousel-control-prev-icon' aria-hidden='true'></span>
                <span className='visually-hidden'>Anterior</span>
            </button>
            <button className='carousel-control-next' type='button' data-bs-target='#carouselExampleCaptions' data-bs-slide='next'>
                <span className='carousel-control-next-icon' aria-hidden='true'></span>
                <span className='visually-hidden'>Siguiente</span>
            </button>
        </div>
    );
}