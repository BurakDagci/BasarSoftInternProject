import React, { useEffect, useRef } from 'react';
import Map from 'ol/Map';
import View from 'ol/View';
import 'ol/ol.css';

const MapComponent = ({ setMap, layers }) => {
    const mapElement = useRef();

    useEffect(() => {
        const initialMap = new Map({
            target: mapElement.current,
            layers: layers,
            view: new View({
                center: [35, 39],
                zoom: 6,
                projection: 'EPSG:4326',
            }),
        });

        setMap(initialMap);

        return () => {
            if (initialMap) {
                initialMap.setTarget(undefined);
            }
        };
        // eslint-disable-next-line react-hooks/exhaustive-deps
    }, []); 

    return (
        <div style={{ width: '100%', height: 'calc(100vh - 58px)' }} ref={mapElement}></div>
    );
};

export default MapComponent;