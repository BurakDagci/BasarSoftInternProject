import React, { useState } from 'react';
import './Popup.css';

const getThemeClassName = (type) => {
    if (!type) return 'theme-default';
    const typeLower = type.toLowerCase();
    if (typeLower === 'point') return 'theme-point';
    if (typeLower === 'polygon') return 'theme-polygon';
    if (typeLower === 'linestring') return 'theme-linestring';
    return 'theme-default';
};

const Popup = ({ feature, onClose, onSave }) => {
    const [name, setName] = useState('');
    const [imageFile, setImageFile] = useState(null);
    const [category, setCategory] = useState('');

    const featureType = feature.getGeometry().getType();
    const themeClass = getThemeClassName(featureType);

    const getCategoryOptions = () => {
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

    const categoryOptions = getCategoryOptions();

    const handleSubmit = (e) => {
        e.preventDefault();
        onSave(name, imageFile, category);
    };

    const handleFileChange = (e) => {
        if (e.target.files.length > 0) {
            setImageFile(e.target.files[0]);
        }
    };

    return (
        <div className="popup-overlay">
            <div className={`popup-content ${themeClass}`} onClick={(e) => e.stopPropagation()}>
                <form onSubmit={handleSubmit}>
                    <h2>Geometri Bilgilerini Girin</h2>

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
                            <label htmlFor="image">Resim:</label>
                            <input
                                id="image"
                                type="file"
                                accept="image/png, image/jpeg"
                                onChange={handleFileChange}
                                required
                            />
                        </>
                    )}

                    <div className="popup-buttons">
                        <button type="submit" className="primary-button">Kaydet</button>
                        <button type="button" onClick={onClose}>İptal</button>
                    </div>
                </form>
            </div>
        </div>
    );
};

export default Popup;