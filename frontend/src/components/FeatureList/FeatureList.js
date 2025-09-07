import React, { useState } from 'react';
import './FeatureList.css';

const FeatureList = ({ features, onFeatureSelect, searchTerm, onSearchChange, onWKTSearch, selectedType, onTypeChange, selectedCategory, onCategoryChange, onClearSelection, isSelectionActive, isLoading, currentPage, totalRecords, pageSize, onPageChange }) => {
    const [wktInput, setWktInput] = useState('');

    const handleSearchClick = () => {
        if (wktInput.trim()) {
            onWKTSearch(wktInput);
        }
    };

    const getTypeClassName = (type) => {
        if (!type) return 'type-default';
        const typeLower = type.toLowerCase();
        if (typeLower === 'point') return 'type-point';
        if (typeLower === 'polygon') return 'type-polygon';
        if (typeLower === 'linestring') return 'type-linestring';
        return 'type-default';
    };

    const totalPages = Math.ceil(totalRecords / pageSize);
    const categoryOptions = [
        "Bina", "Park Alanı", "Göl",
        "Elektrik Direği", "Vana", "Trafo",
        "Doğalgaz Hattı", "Su Hattı", "Yol"
    ];
    return (
        <div className="feature-list-container">
            <h2>Kayıtlı Konumlar</h2>

            {isSelectionActive && (
                <div className="selection-active-banner">
                    <span>Alan seçimi aktif.</span>
                    <button onClick={onClearSelection} className="clear-selection-button">
                        Filtreyi Temizle
                    </button>
                </div>
            )}

            <div className="search-container">
                <input
                    type="text"
                    placeholder="Listede konum ara..."
                    className="search-input"
                    defaultValue={searchTerm}
                    onChange={(e) => onSearchChange(e.target.value)}
                />
            </div>
            <div className="filter-container">
                <label htmlFor="type-filter">Türe Göre Filtrele:</label>
                <select
                    id="type-filter"
                    className="type-filter-dropdown"
                    value={selectedType}
                    onChange={onTypeChange}
                >
                    <option value="all">Tüm Türler</option>
                    <option value="Point">Point</option>
                    <option value="LineString">LineString</option>
                    <option value="Polygon">Polygon</option>
                </select>
            </div>
            <div className="filter-container">
                <label htmlFor="category-filter">Kategoriye Göre Filtrele:</label>
                <select
                    id="category-filter"
                    className="type-filter-dropdown"
                    value={selectedCategory}
                    onChange={onCategoryChange}
                >
                    <option value="all">Tüm Kategoriler</option>
                    {categoryOptions.map(cat => (
                        <option key={cat} value={cat}>{cat}</option>
                    ))}
                </select>
            </div>
            <div className="search-container wkt-search-container">
                <textarea
                    className="wkt-textarea-search"
                    placeholder="WKT ile konuma git... Örn: POINT (35 39)"
                    value={wktInput}
                    onChange={(e) => setWktInput(e.target.value)}
                />
                <button className="wkt-search-button" onClick={handleSearchClick}>Bul</button>
            </div>

            <div className="list-content-wrapper">
                {isLoading ? (
                    <div className="loading-indicator">
                        <div className="spinner"></div>
                        <span>Yükleniyor...</span>
                    </div>
                ) : (
                    <ul className="feature-list">
                        {features.length > 0 ? (
                            features.map((feature) => (
                                <li key={feature.id} className="feature-item" onClick={() => onFeatureSelect(feature.id)}>
                                    <div className="feature-item-content">
                                        <span className="feature-name">{feature.name}</span>
                                        <span className={`feature-type ${getTypeClassName(feature.type)}`}>
                                            {feature.type || 'Belirtilmemiş'}
                                            <span className="feature-category-badge">
                                                {feature.category}
                                            </span>
                                        </span>
                                    </div>
                                </li>
                            ))
                        ) : (
                            <li className="feature-item-empty">
                                Eşleşen konum bulunamadı.
                            </li>
                        )}
                    </ul>
                )}
            </div>

            {totalRecords > 0 && !isLoading && (
                <div className="pagination-controls">
                    <button onClick={() => onPageChange(currentPage - 1)} disabled={currentPage === 1} className="page-btn">&laquo;</button>
                    <span className="page-info">Sayfa <strong>{currentPage}</strong> / {totalPages}</span>
                    <button onClick={() => onPageChange(currentPage + 1)} disabled={currentPage === totalPages} className="page-btn">&raquo;</button>
                </div>
            )}
        </div>
    );
};

export default FeatureList;