import React, { useState, useEffect, useRef } from 'react';
import { Draw } from 'ol/interaction';
import { Vector as VectorSource } from 'ol/source';
import './Navbar.css';

const Navbar = ({ map, onDrawEnd, onStartDraw, onToggleList, onStartSelectDraw, isDrawing }) => {
    const [activeTool, setActiveTool] = useState(null);
    const drawInteractionRef = useRef(null);

    const handleDrawStart = (type) => {
        if (activeTool === type) {
            setActiveTool(null);
            onDrawEnd(null, true);
        } else {
            setActiveTool(type);
            onStartDraw(); 
        }
    };

    const handleSelectStart = () => {
        if (activeTool === 'SelectArea') {
            setActiveTool(null);
            onDrawEnd(null, true);
        } else {
            setActiveTool('SelectArea');
            onStartDraw();
        }
    };

    useEffect(() => {
        if (!isDrawing) {
            setActiveTool(null);
        }
    }, [isDrawing]);


    useEffect(() => {
        if (!map) return;

        if (drawInteractionRef.current) {
            map.removeInteraction(drawInteractionRef.current);
        }

        if (!activeTool || !isDrawing) {
            return;
        }

        const drawType = activeTool === 'SelectArea' ? 'Polygon' : activeTool;

        const newDrawInteraction = new Draw({
            source: new VectorSource(),
            type: drawType,
        });

        newDrawInteraction.on('drawend', (event) => {
            if (activeTool === 'SelectArea') {
                onStartSelectDraw(event.feature);
            } else {
                onDrawEnd(event.feature, false);
            }
            setActiveTool(null);
        });

        map.addInteraction(newDrawInteraction);
        drawInteractionRef.current = newDrawInteraction;

        return () => {
            if (map && newDrawInteraction) {
                map.removeInteraction(newDrawInteraction);
            }
        };
    }, [map, activeTool, isDrawing, onDrawEnd, onStartSelectDraw, onStartDraw]);


    return (
        <nav className="navbar">
            <div className="navbar-brand">BaşarSoft Harita Projesi</div>
            <div className="navbar-buttons">
                <button
                    className={`nav-button ${activeTool === 'Point' ? 'active' : ''}`}
                    onClick={() => handleDrawStart('Point')}
                >
                    Point Ekle
                </button>
                <button
                    className={`nav-button ${activeTool === 'LineString' ? 'active' : ''}`}
                    onClick={() => handleDrawStart('LineString')}
                >
                    LineString Ekle
                </button>
                <button
                    className={`nav-button ${activeTool === 'Polygon' ? 'active' : ''}`}
                    onClick={() => handleDrawStart('Polygon')}
                >
                    Polygon Ekle
                </button>
                <button
                    className={`nav-button select-button ${activeTool === 'SelectArea' ? 'active' : ''}`}
                    onClick={handleSelectStart}
                >
                    Alan ile Seç
                </button>
            </div>
            <button className="nav-button toggle-list-button" onClick={onToggleList}>
                Listeyi Gizle/Göster
            </button>
        </nav>
    );
};

export default Navbar;