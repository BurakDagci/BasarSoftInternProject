import React from 'react';
import './EditToolbar.css';

const EditToolbar = ({ onSave, onCancel }) => {
    return (
        <div className="edit-toolbar-container">
            <div className="edit-toolbar">
                <button onClick={onCancel} className="toolbar-button cancel">
                    İptal
                </button>
                <button onClick={onSave} className="toolbar-button save">
                    Değişiklikleri Kaydet
                </button>
            </div>
        </div>
    );
};

export default EditToolbar;