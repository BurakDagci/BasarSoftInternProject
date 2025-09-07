import React, { useState, useEffect } from 'react';
import './Popup.css';

const getThemeClassName = (type) => {
    if (!type) return 'theme-default';
    const typeLower = type.toLowerCase();
    if (typeLower === 'point') return 'theme-point';
    if (typeLower === 'polygon') return 'theme-polygon';
    if (typeLower === 'linestring') return 'theme-linestring';
    return 'theme-default';
};

const getCategoryOptions = (featureType) => {
    const type = featureType.toLowerCase();
    if (type === 'point') {
        return ['Elektrik Direği', 'Bina', 'Vana', 'Trafo', 'Point (Kuralsız)'];
    }
    if (type === 'linestring') {
        return ['Doğalgaz Hattı', 'Su Hattı', 'Yol', 'LineString (Kuralsız)'];
    }
    if (type === 'polygon') {
        return ['Park Alanı', 'Göl', 'Polygon (Kuralsız)'];
    }
    return [];
};


const EditPopup = ({ feature, onClose, onUpdate, onDeleteRequest }) => {
    const [name, setName] = useState('');
    const [category, setCategory] = useState('');
    const [newImageFile, setNewImageFile] = useState(null);

    useEffect(() => {
        if (feature) {
            setName(feature.get('name') || '');
            setCategory(feature.get('category') || '');
        }
    }, [feature]);

    const handleUpdate = (e) => {
        e.preventDefault();
        onUpdate(feature.getId(), name, category, newImageFile);
    };

    const handleDeleteRequestClick = () => {
        onDeleteRequest(feature.getId(), name);
    };

    if (!feature) return null;

    const featureType = feature.get('type') || feature.getGeometry().getType();
    const themeClass = getThemeClassName(featureType);
    const currentImagePath = feature.get('imagePath');
    const currentImageUrl = currentImagePath ? `http://localhost:5158/${currentImagePath}` : null;
    const categoryOptions = getCategoryOptions(featureType);

    return (
        <div className="popup-overlay">
            <div className={`popup-content ${themeClass}`} onClick={(e) => e.stopPropagation()}>
                <form onSubmit={handleUpdate}>
                    <h2>Geometriyi Düzenle</h2>

                    <label htmlFor="name">İsim:</label>
                    <input
                        id="name"
                        type="text"
                        value={name}
                        onChange={(e) => setName(e.target.value)}
                        required
                    />

                    {categoryOptions.length > 0 && (
                        <>
                            <label htmlFor="category">Kategori:</label>
                            <select
                                id="category"
                                value={category}
                                onChange={(e) => setCategory(e.target.value)}
                                required
                            >
                                <option value="" disabled>Seçiniz...</option>
                                {categoryOptions.map(opt => (
                                    <option key={opt} value={opt}>{opt}</option>
                                ))}
                            </select>
                        </>
                    )}

                    {featureType.toLowerCase() === 'point' && (
                        <>
                            <label>Mevcut Resim:</label>
                            {currentImageUrl ? (
                                <img src={currentImageUrl} alt="Mevcut Konum" className="popup-preview-image" />
                            ) : (
                                <p>Bu nokta için resim yüklenmemiş.</p>
                            )}

                            <label htmlFor="image-update">Resmi Değiştir:</label>
                            <input
                                id="image-update"
                                type="file"
                                accept="image/png, image/jpeg"
                                onChange={(e) => setNewImageFile(e.target.files[0])}
                            />
                        </>
                    )}
                    <div className="popup-buttons">
                        <button type="submit" className="primary-button">Güncelle</button>
                        <button type="button" onClick={handleDeleteRequestClick} className="delete-button">Sil</button>
                        <button type="button" onClick={onClose}>İptal</button>
                    </div>
                </form>
            </div>
        </div>
    );
};

export default EditPopup;