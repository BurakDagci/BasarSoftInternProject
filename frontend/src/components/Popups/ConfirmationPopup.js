import React from 'react';
import './Popup.css';

const ConfirmationPopup = ({ message, onConfirm, onCancel }) => {
    if (!message) {
        return null;
    }

    return (
        <div className="popup-overlay">
            <div className="popup-content">
                <h2>Onay</h2>
                <p>{message}</p>
                <div className="popup-buttons">
                    <button type="button" onClick={onConfirm} className="delete-button">Evet, Sil</button>
                    <button type="button" onClick={onCancel}>İptal</button>
                </div>
            </div>
        </div>
    );
};

export default ConfirmationPopup;