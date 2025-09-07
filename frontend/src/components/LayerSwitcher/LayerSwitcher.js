import React, { useState } from 'react'; 
import './LayerSwitcher.css';

const GEOMETRY_ICONS = {
    Point: {
        icon: (
            <svg viewBox="0 0 24 24" fill="none" stroke="currentColor" strokeWidth="2" strokeLinecap="round" strokeLinejoin="round">
                <circle cx="12" cy="12" r="3" />
            </svg>
        ),
        name: 'Noktaları Göster/Gizle'
    },
    Polygon: {
        icon: (
            <svg viewBox="0 0 24 24" fill="none" stroke="currentColor" strokeWidth="2" strokeLinecap="round" strokeLinejoin="round">
                <path d="M12 2L2 7l10 5 10-5-10-5zM2 17l10 5 10-5M2 7v10" />
            </svg>
        ),
        name: 'Alanları Göster/Gizle'
    },
    LineString: {
        icon: (
            <svg viewBox="0 0 24 24" fill="none" stroke="currentColor" strokeWidth="2" strokeLinecap="round" strokeLinejoin="round">
                <path d="M3 18l6-6a5 5 0 0 1 7 0l6 6" />
                <path d="M3 6l6 6a5 5 0 0 0 7 0l6-6" />
            </svg>
        ),
        name: 'Çizgileri Göster/Gizle'
    },
};

const CATEGORY_ICON = {
    icon: (
        <svg viewBox="0 0 24 24" fill="none" stroke="currentColor" strokeWidth="2" strokeLinecap="round" strokeLinejoin="round">
            <path d="M20.59 13.41l-7.17 7.17a2 2 0 0 1-2.83 0L2 12V2h10l8.59 8.59a2 2 0 0 1 0 2.82z" />
            <line x1="7" y1="7" x2="7.01" y2="7" />
        </svg>
    ),
    name: 'Kategorileri Filtrele'
};

const LayerSwitcher = ({ visibleTypes, onTypeToggle, visibleCategories, onCategoryToggle, allCategories }) => {
    const [isCategoryPanelOpen, setIsCategoryPanelOpen] = useState(false);
    const [isHovered, setIsHovered] = useState(false);

    return (
        <div
            className="layer-switcher-wrapper"
            onMouseEnter={() => setIsHovered(true)}
            onMouseLeave={() => setIsHovered(false)}
        >
            <div className={`interactive-orb-switcher ${isHovered || isCategoryPanelOpen ? 'hovered' : ''}`}>
                <div className="interactive-orb-icon">
                    <svg xmlns="http://www.w3.org/2000/svg" viewBox="0 0 24 24" fill="none" stroke="currentColor" strokeWidth="1.5">
                        <path d="M21 16V8a2 2 0 0 0-1-1.73l-7-4a2 2 0 0 0-2 0l-7 4A2 2 0 0 0 3 8v8a2 2 0 0 0 1 1.73l7 4a2 2 0 0 0 2 0l7-4A2 2 0 0 0 21 16z"></path>
                        <polyline points="3.27 6.96 12 12.01 20.73 6.96"></polyline>
                        <line x1="12" y1="22.08" x2="12" y2="12"></line>
                    </svg>
                </div>
                <div className="interactive-orb-buttons">
                    {Object.keys(GEOMETRY_ICONS).map(type => (
                        <button
                            key={type}
                            className={`orb-btn ${visibleTypes[type] ? 'active' : ''}`}
                            onClick={() => onTypeToggle(type)}
                            title={GEOMETRY_ICONS[type].name}
                        >
                            {GEOMETRY_ICONS[type].icon}
                        </button>
                    ))}
                    <button
                        className={`orb-btn category-btn ${isCategoryPanelOpen ? 'active' : ''}`}
                        onClick={() => setIsCategoryPanelOpen(!isCategoryPanelOpen)}
                        title={CATEGORY_ICON.name}
                    >
                        {CATEGORY_ICON.icon}
                    </button>
                </div>
            </div>

            <div className={`category-panel ${isCategoryPanelOpen ? 'visible' : ''}`}>
                <h4>Kategoriler</h4>
                <ul className="category-list">
                    {allCategories.map(category => (
                        <li key={category}>
                            <label>
                                <input
                                    type="checkbox"
                                    checked={!!visibleCategories[category]}
                                    onChange={() => onCategoryToggle(category)}
                                />
                                {category}
                            </label>
                        </li>
                    ))}
                </ul>
            </div>
        </div>
    );
};

export default LayerSwitcher;