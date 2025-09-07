import React from 'react';
import './Popup.css';
import WKT from 'ol/format/WKT';

const getThemeClassName = (type) => {
    if (!type) return 'theme-default';
    const typeLower = type.toLowerCase();
    if (typeLower === 'point') return 'theme-point';
    if (typeLower === 'polygon') return 'theme-polygon';
    if (typeLower === 'linestring') return 'theme-linestring';
    return 'theme-default';
};

const InfoPopup = ({ feature, address, onClose, onEdit, pointsInPolygonCount, geometryInfo, map, onStartTranslate, onStartModify }) => {
    if (!feature) return null;

    const featureName = feature.get('name') || 'İsimsiz Konum';
    const featureType = feature.get('type') || feature.getGeometry().getType();
    const featureId = feature.getId();
    const imagePath = feature.get('imagePath');
    const featureCategory = feature.get('category'); 

    const wktFormat = new WKT();
    const wktGeometry = wktFormat.writeGeometry(
        feature.getGeometry().clone().transform(map.getView().getProjection(), 'EPSG:4326') 
    );

    const themeClass = getThemeClassName(featureType);

    const imageUrl = imagePath ? `http://localhost:5158/${imagePath}` : null;
    const isPoint = feature.getGeometry().getType() === 'Point';


    return (
        <div className="popup-overlay" onClick={onClose}>
            <div className={`popup-content info-popup ${themeClass}`} onClick={(e) => e.stopPropagation()}>
                <div className="info-header">
                    <div className="header-content-left">
                        <svg xmlns="http://www.w3.org/2000/svg" width="24" height="24" viewBox="0 0 24 24" fill="none" stroke="currentColor" strokeWidth="2" strokeLinecap="round" strokeLinejoin="round"><path d="M21 10c0 7-9 13-9 13s-9-6-9-13a9 9 0 0 1 18 0z"></path><circle cx="12" cy="10" r="3"></circle></svg>
                        <span className="feature-name-badge">{featureName}</span>
                        <span className="feature-type-badge">{featureType}</span>
                        <span className="feature-type-badge">{featureCategory}</span>

                    </div>
                    <div className="header-content-right">
                        <span className="feature-id-badge">ID: {featureId}</span>
                    </div>
                </div>

                <div className="info-body">
                    {imageUrl && (
                        <div className="info-section">
                            <label>Konum Resmi</label>
                            <img src={imageUrl} alt={featureName} className="info-popup-image" />
                        </div>
                    )}

                    <div className="info-section">
                        <label>Adres Bilgisi</label>
                        <p>{address ? address : 'Adres bilgisi yükleniyor...'}</p>
                    </div>

                    {geometryInfo && (
                        <div className="info-section">
                            <label>{geometryInfo.label}</label>
                            <p className="geometry-data">{geometryInfo.value}</p>
                        </div>
                    )}

                    <div className="info-section">
                        <label>WKT Verisi</label>
                        <textarea readOnly value={wktGeometry} className="wkt-display" />
                    </div>
                </div>

                {typeof pointsInPolygonCount === 'number' && (
                    <div className="polygon-info-footer">
                        <p>İçerdiği Point sayısı: <strong>{pointsInPolygonCount}</strong></p>
                    </div>
                )}

                <div className="popup-buttons">
                    <button type="button" onClick={onClose}>Kapat</button>
                    <button onClick={onStartTranslate} className="popup-button">Yer Değiştir</button>

                    {!isPoint && (
                        <button onClick={onStartModify} className="popup-button">
                            Çizimi Güncelle
                        </button>
                    )}
                    <button type="button" onClick={onEdit} className="primary-button">Düzenle</button>
                </div>
            </div>
        </div>
    );
};

export default InfoPopup;