import React from 'react';
import './CancelDrawButton.css';

const CancelDrawButton = ({ onCancel }) => {
    return (
        <div className="cancel-draw-container">
            <button
                onClick={onCancel}
                className="cancel-draw-button"
            >
                <svg xmlns="http://www.w3.org/2000/svg" width="20" height="20" viewBox="0 0 24 24" fill="none" stroke="currentColor" strokeWidth="2.5" strokeLinecap="round" strokeLinejoin="round">
                    <line x1="18" y1="6" x2="6" y2="18"></line>
                    <line x1="6" y1="6" x2="18" y2="18"></line>
                </svg>
                <span>İptal Et</span>
            </button>
        </div>
    );
};

export default CancelDrawButton;