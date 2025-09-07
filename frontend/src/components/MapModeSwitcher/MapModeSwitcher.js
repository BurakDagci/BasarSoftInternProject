import React from 'react';
import './MapModeSwitcher.css';

const MapIcon = () => (
    <svg xmlns="http://www.w3.org/2000/svg" viewBox="0 0 24 24">
        <path d="M20.5 3l-.16.03L15 5.1 9 3 3.36 4.9c-.21.07-.36.25-.36.48V20.5c0 .28.22.5.5.5l.16-.03L9 18.9l6 2.1 5.64-1.9c.21-.07.36-.25-.36-.48V3.5c0-.28-.22-.5-.5-.5zM15 19l-6-2.11V5l6 2.11V19z" />
    </svg>
);

const SatelliteIcon = () => (
    <svg xmlns="http://www.w3.org/2000/svg" viewBox="0 0 24 24">
        <path d="M19 3H5c-1.1 0-2 .9-2 2v14c0 1.1.9 2 2 2h14c1.1 0 2-.9 2-2V5c0-1.1-.9-2-2-2zM5 19V5h14v14H5zm10-11c-1.1 0-2 .9-2 2s.9 2 2 2 2-.9 2-2-.9-2-2-2z" />
    </svg>
);

const MapModeSwitcher = ({ currentMode, onModeChange }) => {
    return (
        <div className="premium-switcher-container">
            <div className="switcher-background">
                <div className={`switcher-thumb ${currentMode}`}></div>
            </div>

            <div className="switcher-options">
                <button
                    className={`switcher-btn ${currentMode === 'osm' ? 'active' : ''}`}
                    onClick={() => onModeChange('osm')}
                    title="Standart Harita"
                >
                    <MapIcon />
                    <span>Standart</span>
                </button>

                <button
                    className={`switcher-btn ${currentMode === 'satellite' ? 'active' : ''}`}
                    onClick={() => onModeChange('satellite')}
                    title="Uydu Görüntüsü"
                >
                    <SatelliteIcon />
                    <span>Uydu</span>
                </button>
            </div>
        </div>
    );
};

export default MapModeSwitcher;