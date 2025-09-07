import React, { useState, useEffect, useCallback, useMemo } from 'react';
import axios from 'axios';
import MapComponent from './components/MapComponent/MapComponent';
import Navbar from './components/Navbar/Navbar';
import Popup from './components/Popups/Popup';
import EditPopup from './components/Popups/EditPopup';
import ConfirmationPopup from './components/Popups/ConfirmationPopup';
import InfoPopup from './components/Popups/InfoPopup';
import FeatureList from './components/FeatureList/FeatureList';
import MapModeSwitcher from './components/MapModeSwitcher/MapModeSwitcher';
import frontendService from './services/frontendService';
import LayerSwitcher from './components/LayerSwitcher/LayerSwitcher';
import CancelDrawButton from './components/CancelDrawButton/CancelDrawButton';
import EditController from './components/EditController/EditController';
import EditToolbar from './components/EditToolbar/EditToolbar';
import { debounce } from 'lodash';

import { ToastContainer, toast } from 'react-toastify';
import 'react-toastify/dist/ReactToastify.css';

import WKT from 'ol/format/WKT';
import Feature from 'ol/Feature';
import { Vector as VectorSource } from 'ol/source';
import { Vector as VectorLayer } from 'ol/layer';
import TileLayer from 'ol/layer/Tile';
import { Style, Fill, Stroke, Icon, Circle as CircleStyle } from 'ol/style';
import GeoJSON from 'ol/format/GeoJSON';
import OSM from 'ol/source/OSM';
import XYZ from 'ol/source/XYZ';
import { getArea, getLength } from 'ol/sphere';
import { Point } from 'ol/geom';

import { union, featureCollection, booleanPointInPolygon, booleanContains } from '@turf/turf';

import basarsoft from './assets/basarsoft.png';
import './App.css';


const osmLayer = new TileLayer({
    source: new OSM(),
    visible: true,
});

const satelliteLayer = new TileLayer({
    source: new XYZ({
        url: 'https://server.arcgisonline.com/ArcGIS/rest/services/World_Imagery/MapServer/tile/{z}/{y}/{x}',
        attributions: 'Tiles © Esri',
        maxZoom: 19
    }),
    visible: false,
});
const ALL_CATEGORIES = [
    "Bina", "Park Alanı", "Göl", "Elektrik Direği", "Vana", "Trafo",
    "Doğalgaz Hattı", "Su Hattı", "Yol"
];

function styleFunction(feature) {
    const geometryType = feature.getGeometry().getType();
    if (geometryType === 'Polygon') {
        return new Style({
            fill: new Fill({ color: 'rgba(51, 153, 204, 0.5)' }),
        });
    }
    if (geometryType === 'Point') {
        return new Style({
            image: new Icon({ src: basarsoft, anchor: [0.5, 1] }),
        });
    }
    return new Style({
        fill: new Fill({ color: 'rgba(255, 255, 255, 0.2)' }),
        stroke: new Stroke({ color: '#3399CC', width: 3 }),
    });
}

const unionStyle = new Style({
    stroke: new Stroke({ color: '#3399CC', width: 3, }),
});

const selectionStyle = new Style({
    fill: new Fill({ color: 'rgba(255, 255, 255, 0.2)' }),
    stroke: new Stroke({ color: '#ffcc33', width: 3, lineDash: [10, 10] }),
});

const wktSearchPointStyle = new Style({
    image: new CircleStyle({
        radius: 8,
        fill: new Fill({ color: 'rgba(255, 255, 0, 0.8)' }),
        stroke: new Stroke({ color: 'black', width: 2 }),
    }),
});

const wktSearchPolygonStyle = new Style({
    fill: new Fill({ color: 'rgba(128, 128, 128, 0.5)' }),
    stroke: new Stroke({ color: '#333', width: 2, lineDash: [8, 8] }),
});


function App() {
    const [map, setMap] = useState(null);
    const [featuresList, setFeaturesList] = useState([]);
    const [allMapFeatures, setAllMapFeatures] = useState([]);
    const [searchTerm, setSearchTerm] = useState('');
    const [selectedType, setSelectedType] = useState('all');
    const [selectedCategory, setSelectedCategory] = useState('all'); 
    const [isListVisible, setIsListVisible] = useState(true);
    const [showAddPopup, setShowAddPopup] = useState(false);
    const [showEditPopup, setShowEditPopup] = useState(false);
    const [showInfoPopup, setShowInfoPopup] = useState(false);
    const [popupAddress, setPopupAddress] = useState('');
    const [newFeature, setNewFeature] = useState(null);
    const [drawingGeometryType, setDrawingGeometryType] = useState(null); 
    const [selectedFeature, setSelectedFeature] = useState(null);
    const [isDrawing, setIsDrawing] = useState(false);
    const [editMode, setEditMode] = useState(null);
    const [originalFeatureGeometry, setOriginalFeatureGeometry] = useState(null);
    const [confirmation, setConfirmation] = useState({ show: false, message: '' });
    const [idToDelete, setIdToDelete] = useState(null);
    const [pointsInPolygonCount, setPointsInPolygonCount] = useState(null);
    const [geometryInfo, setGeometryInfo] = useState(null);
    const [selectionFilter, setSelectionFilter] = useState(null);
    const [mapMode, setMapMode] = useState('osm');
    const [visibleTypes, setVisibleTypes] = useState({
        Point: true,
        Polygon: true,
        LineString: true,
    });
    const [visibleCategories, setVisibleCategories] = useState(() => {
        const initialState = {};
        ALL_CATEGORIES.forEach(cat => {
            initialState[cat] = true; 
        });
        return initialState;
    });
    const [currentPage, setCurrentPage] = useState(1);
    const [pageSize] = useState(10);
    const [totalRecords, setTotalRecords] = useState(0);
    const [isLoading, setIsLoading] = useState(true);

    const [featureSource] = useState(new VectorSource());
    const [unionSource] = useState(new VectorSource());
    const [selectionSource] = useState(new VectorSource());
    const [wktSearchSource] = useState(new VectorSource());

    const [featureLayer] = useState(new VectorLayer({ source: featureSource, style: styleFunction }));
    const [unionLayer] = useState(new VectorLayer({ source: unionSource, style: unionStyle }));
    const [selectionLayer] = useState(new VectorLayer({ source: selectionSource, style: selectionStyle }));
    const [wktSearchLayer] = useState(new VectorLayer({ source: wktSearchSource }));


    useEffect(() => {
        const fetchAllGeometriesForMap = async () => {
            try {
                const response = await frontendService.getAllMapPoints();
                setAllMapFeatures(response.data.data || []);
            } catch (error) {
                console.error("Harita geometrileri yüklenirken bir hata oluştu:", error);
                toast.error('Harita verileri yüklenirken bir hata oluştu.');
            }
        };
        fetchAllGeometriesForMap();
    }, []);

    useEffect(() => {
        const fetchPaginatedGeometries = async () => {
            setIsLoading(true);
            try {
                const response = await frontendService.getAllPoints(currentPage, pageSize, searchTerm, selectedType, selectedCategory);
                const apiData = response.data;
                setFeaturesList(apiData.data || []);
                setTotalRecords(apiData.totalRecords || 0);
            } catch (error) {
                console.error("Geometriler yüklenirken bir hata oluştu:", error);
                toast.error('Geometriler yüklenirken bir hata oluştu.');
            } finally {
                setIsLoading(false);
            }
        };
        fetchPaginatedGeometries();
    }, [currentPage, pageSize, searchTerm, selectedType, selectedCategory]);


    useEffect(() => {
        if (!map) return;
        const wktFormat = new WKT();
        const featuresToShow = allMapFeatures.filter(data => {
            if (!data.wkt) return false;
            const geometryType = wktFormat.readGeometry(data.wkt).getType();
            const category = data.category;

            const isTypeVisible = visibleTypes[geometryType];
            const isCategoryVisible = !category || category.endsWith("(Kuralsız)") || visibleCategories[category];

            return isTypeVisible && isCategoryVisible;
        }).map(data => {
            const geometry = wktFormat.readGeometry(data.wkt, {
                dataProjection: 'EPSG:4326',
                featureProjection: map.getView().getProjection()
            });
            const feature = new Feature({ ...data, geometry });
            feature.setId(data.id);
            return feature;
        });
        featureSource.clear();
        featureSource.addFeatures(featuresToShow);
    }, [allMapFeatures, visibleTypes, visibleCategories, map, featureSource]);

    useEffect(() => {
        if (!map) return;
        const updateUnion = () => {
            unionSource.clear();
            const polygons = featureSource.getFeatures().filter(f => f.getGeometry().getType() === 'Polygon');
            if (polygons.length > 1) {
                const geoJsonFormat = new GeoJSON({ featureProjection: 'EPSG:4326', dataProjection: map.getView().getProjection() });
                const turfPolygons = polygons.map(p => geoJsonFormat.writeFeatureObject(p));
                try {
                    const collection = featureCollection(turfPolygons);
                    const merged = union(collection);
                    if (merged) {
                        const unionGeometry = geoJsonFormat.readGeometry(merged.geometry, { dataProjection: 'EPSG:4326', featureProjection: map.getView().getProjection() });
                        unionSource.addFeature(new Feature(unionGeometry));
                    }
                } catch (e) {
                    console.error("Turf.union hatası:", e);
                }
            }
        };
        featureSource.on(['addfeature', 'removefeature'], updateUnion);
        updateUnion();
        return () => featureSource.un(['addfeature', 'removefeature'], updateUnion);
    }, [map, featureSource, unionSource]);

    useEffect(() => {
        if (!map || isDrawing || editMode) return;
        const handleMapClick = async (event) => {
            const wktFeature = map.forEachFeatureAtPixel(event.pixel, f => f, { layerFilter: layer => layer === wktSearchLayer });
            if (wktFeature) {
                setNewFeature(wktFeature);
                setShowAddPopup(true);
                return;
            }
            const feature = map.forEachFeatureAtPixel(event.pixel, f => f, { layerFilter: layer => layer === featureLayer });
            if (feature) {
                setSelectedFeature(feature);
                setShowInfoPopup(true);
                setPopupAddress('');
                setGeometryInfo(null);
                setPointsInPolygonCount(null);
                const geometry = feature.getGeometry();
                if (geometry.getType() === 'Polygon') {
                    const area = getArea(geometry, { projection: map.getView().getProjection() });
                    setGeometryInfo({ label: 'Alan', value: area > 10000 ? `${(area / 1000000).toFixed(2)} km²` : `${area.toFixed(2)} m²` });
                    const turfPolygon = new GeoJSON({ featureProjection: 'EPSG:4326', dataProjection: map.getView().getProjection() }).writeFeatureObject(feature);
                    let pointCount = 0;
                    featureSource.forEachFeature(f => {
                        if (f.getGeometry().getType() === 'Point') {
                            const turfPoint = new GeoJSON({ featureProjection: 'EPSG:4326', dataProjection: map.getView().getProjection() }).writeFeatureObject(f);
                            if (booleanPointInPolygon(turfPoint, turfPolygon)) pointCount++;
                        }
                    });
                    setPointsInPolygonCount(pointCount);
                } else if (geometry.getType() === 'LineString') {
                    const length = getLength(geometry, { projection: map.getView().getProjection() });
                    setGeometryInfo({ label: 'Uzunluk', value: length > 1000 ? `${(length / 1000).toFixed(2)} km` : `${length.toFixed(2)} m` });
                }
                try {
                    const transformedCoord = new Point(event.coordinate).transform(map.getView().getProjection(), 'EPSG:4326').getCoordinates();
                    const apiUrl = `https://nominatim.openstreetmap.org/reverse?format=json&lat=${transformedCoord[1]}&lon=${transformedCoord[0]}`;
                    const response = await axios.get(apiUrl);
                    setPopupAddress(response.data.display_name || 'Bu koordinata ait adres bilgisi bulunamadı.');
                } catch (error) {
                    setPopupAddress('Adres bilgisi alınamadı.');
                }
            }
        };
        map.on('click', handleMapClick);
        return () => map.un('click', handleMapClick);
    }, [map, isDrawing, editMode, featureLayer, wktSearchLayer, featureSource]);


    const handleStartTranslate = () => {
        if (!selectedFeature) return;
        setOriginalFeatureGeometry(selectedFeature.getGeometry().clone());
        setShowInfoPopup(false);
        setEditMode('translate');
    };

    const handleStartModify = () => {
        if (!selectedFeature) return;
        setOriginalFeatureGeometry(selectedFeature.getGeometry().clone());
        setShowInfoPopup(false);
        setEditMode('modify');
    };

    const handleCancelEdit = () => {
        if (selectedFeature && originalFeatureGeometry) {
            selectedFeature.setGeometry(originalFeatureGeometry);
        }
        setEditMode(null);
        setOriginalFeatureGeometry(null);
    };

    const handleSaveEdit = () => {
        if (!selectedFeature) return;

        const wktFormat = new WKT();
        const newWkt = wktFormat.writeGeometry(
            selectedFeature.getGeometry().clone().transform(map.getView().getProjection(), 'EPSG:4326')
        );

        const id = selectedFeature.getId();
        const name = selectedFeature.get('name');
        const category = selectedFeature.get('category');

        handleUpdate(id, name, category, null, newWkt);

        setEditMode(null);
    };

    const handleCancelDraw = () => {
        setIsDrawing(false);
    };

    const handleMapModeChange = (selectedMode) => {
        osmLayer.setVisible(selectedMode === 'osm');
        satelliteLayer.setVisible(selectedMode === 'satellite');
        setMapMode(selectedMode);
    };

    const handleTypeChange = (event) => {
        setSelectedType(event.target.value);
        setCurrentPage(1); 
    };
    const handleCategoryChange = (event) => {
        setSelectedCategory(event.target.value);
        setCurrentPage(1); 
    };
    const handleTypeToggle = (type) => {
        setVisibleTypes(prevTypes => ({
            ...prevTypes,
            [type]: !prevTypes[type]
        }));
    };
    const handleCategoryToggle = (category) => {
        setVisibleCategories(prevCats => ({
            ...prevCats,
            [category]: !prevCats[category]
        }));
    };
    const handlePageChange = (newPage) => {
        const totalPages = Math.ceil(displayTotalRecords / pageSize); 
        if (newPage > 0 && newPage <= totalPages && newPage !== currentPage) {
            setCurrentPage(newPage);
        }
    };

    const closeAllPopups = () => {
        setShowAddPopup(false);
        setShowEditPopup(false);
        setShowInfoPopup(false);
        setNewFeature(null);
        setSelectedFeature(null);
        setPointsInPolygonCount(null);
        wktSearchSource.clear();
    };

    const handleDrawEnd = (feature, isCancel = false) => {
        setIsDrawing(false);
        if (isCancel || !feature) {
            return;
        }
        featureSource.removeFeature(feature);
        setNewFeature(feature);
        setDrawingGeometryType(feature.getGeometry().getType()); 
        setShowAddPopup(true);
    };

    const handleStartSelectDraw = (selectionFeature) => {
        setIsDrawing(false);
        selectionSource.clear();
        selectionSource.addFeature(selectionFeature);
        const geoJsonFormat = new GeoJSON({ featureProjection: 'EPSG:4326', dataProjection: map.getView().getProjection() });
        const turfSelectionPolygon = geoJsonFormat.writeFeatureObject(selectionFeature);
        const featuresInside = [];
        featureSource.forEachFeature(feature => {
            const turfFeature = geoJsonFormat.writeFeatureObject(feature);
            if (booleanContains(turfSelectionPolygon, turfFeature)) {
                featuresInside.push(feature.getId());
            }
        });
        setSelectionFilter(featuresInside);
        setCurrentPage(1);
    };

    const clearSelection = () => {
        selectionSource.clear();
        setSelectionFilter(null);
        setCurrentPage(1);
    };

    const handleSave = async (name, imageFile, category) => {
        if (!newFeature || !map) return;
        closeAllPopups();

        const wktFormat = new WKT();
        const wktGeometry = wktFormat.writeGeometry(newFeature.getGeometry().clone().transform(map.getView().getProjection(), 'EPSG:4326'));
        const dataToSend = { name, wkt: wktGeometry, imageFile, category };

        try {
            const response = await frontendService.addPoint(dataToSend);
            const newApiFeature = response.data.data;


            setAllMapFeatures(prevList => [...prevList, newApiFeature]);

            const newTotalRecords = totalRecords + 1;
            setTotalRecords(newTotalRecords);

            const newTotalPages = Math.ceil(newTotalRecords / pageSize);
            setCurrentPage(newTotalPages);

            toast.success('Geometri başarıyla kaydedildi!');
        } catch (error) {
            const errorMessage = error.response?.data?.errors?.[0] || 'Kaydetme sırasında bir hata oluştu!';
            toast.error(errorMessage);
        }
    };

    const executeDelete = async (id) => {
        if (!id) return;
        cancelConfirmation();
        closeAllPopups();

        try {
            await frontendService.deletePoint(id);
            toast.success('Geometri başarıyla silindi!');

            setAllMapFeatures(prevList => prevList.filter(item => item.id !== id));

            setFeaturesList(prevList => prevList.filter(item => item.id !== id));

            const newTotalRecords = totalRecords - 1;
            setTotalRecords(newTotalRecords);


            if (featuresList.length === 1 && currentPage > 1) {
                setCurrentPage(currentPage - 1);
            } else {

            }

        } catch (error) {
            const errorMessage = error.response?.data?.errors?.[0] || 'Silme işlemi sırasında bir hata oluştu!';
            toast.error(errorMessage);
        }
    };

    const handleStartDraw = () => {
        setIsDrawing(true);
        clearSelection();
    }

    const handleWKTSearch = (wktString) => {
        if (!map) return;
        wktSearchSource.clear();
        try {
            const wktFormat = new WKT();
            const geometry = wktFormat.readGeometry(wktString, {
                dataProjection: 'EPSG:4326',
                featureProjection: map.getView().getProjection()
            });
            const newWktFeature = new Feature({ geometry });
            const type = geometry.getType();
            if (type === 'Point') {
                newWktFeature.setStyle(wktSearchPointStyle);
            } else {
                newWktFeature.setStyle(wktSearchPolygonStyle);
            }
            wktSearchSource.addFeature(newWktFeature);
            map.getView().fit(geometry.getExtent(), {
                duration: 1000,
                maxZoom: 17,
                padding: [100, 100, 100, 100]
            });
        } catch (error) {
            toast.error('Geçersiz WKT formatı girdiniz!');
        }
    };

    const openEditPopup = () => {
        setShowInfoPopup(false);
        setShowEditPopup(true);
    };

    const requestDelete = (id, name) => {
        setIdToDelete(id);
        setConfirmation({ show: true, message: `'${name}' isimli geometriyi silmek istediğinizden emin misiniz?` });
    };

    const cancelConfirmation = () => {
        setConfirmation({ show: false, message: '' });
        setIdToDelete(null);
    };

    const toggleListVisibility = useCallback(() => setIsListVisible(prev => !prev), []);

    const handleFeatureSelect = (featureId) => {
        const feature = featureSource.getFeatureById(featureId);
        if (feature && map) {
            map.getView().fit(feature.getGeometry().getExtent(), { padding: [50, 50, 50, 50], duration: 1000, maxZoom: 15 });
        }
    };

    const handleUpdate = async (id, newName, newCategory, newImageFile, newWkt) => {
        if (!id || !map) return;

        const featureToUpdate = featureSource.getFeatureById(id);
        if (!featureToUpdate) {
            toast.error("Güncellenecek öğe haritada bulunamadı.");
            return;
        }


        const wktFormat = new WKT();
        const wktGeometry = newWkt
            ? newWkt
            : wktFormat.writeGeometry(featureToUpdate.getGeometry().clone().transform(map.getView().getProjection(), 'EPSG:4326'));

        const dataToSend = {
            name: newName,
            category: newCategory,
            WKT: wktGeometry,
            imageFile: newImageFile
        };

        try {
            const response = await frontendService.updatePoint(id, dataToSend);
            const updatedApiFeature = response.data.data;

            setAllMapFeatures(prevList => prevList.map(item => item.id === id ? { ...item, ...updatedApiFeature } : item));
            setFeaturesList(prevList => prevList.map(item => item.id === id ? { ...item, ...updatedApiFeature } : item));

            toast.success(`'${newName}' başarıyla güncellendi!`);
            closeAllPopups();

        } catch (error) {
            toast.error(`Güncelleme Başarısız: ${error.message}`);

            if (originalFeatureGeometry) {
                const featureToRevert = featureSource.getFeatureById(id);
                if (featureToRevert) {
                    featureToRevert.setGeometry(originalFeatureGeometry);
                }
            }
        } finally {
            setOriginalFeatureGeometry(null);
        }
    };


    const debouncedSearch = useMemo(
        () => debounce((text) => {
            setCurrentPage(1);
            setSearchTerm(text);
        }, 500),
        []
    );


    const filteredData = useMemo(() => {
        let data = selectionFilter
            ? allMapFeatures.filter(feature => selectionFilter.includes(feature.id))
            : allMapFeatures;
        if (searchTerm) {
            data = data.filter(feature =>
                feature.name.toLowerCase().includes(searchTerm.toLowerCase())
            );
        }
        if (selectedType && selectedType !== 'all') {
            data = data.filter(feature => feature.type.toLowerCase() === selectedType.toLowerCase());
        }
        return data;
    }, [selectionFilter, allMapFeatures, searchTerm, selectedType]);

    const featuresToDisplay = selectionFilter
        ? filteredData.slice((currentPage - 1) * pageSize, currentPage * pageSize)
        : featuresList;

    const displayTotalRecords = selectionFilter
        ? filteredData.length
        : totalRecords;

    return (
        <div className={`App ${editMode ? 'edit-mode-' + editMode : ''}`}>
            <Navbar
                map={map}
                onDrawEnd={handleDrawEnd}
                onStartDraw={handleStartDraw}
                onToggleList={toggleListVisibility}
                onStartSelectDraw={handleStartSelectDraw}
                isDrawing={isDrawing}
            />
            {editMode && <EditToolbar onSave={handleSaveEdit} onCancel={handleCancelEdit} />}
            <div className="main-container">
                <div className="map-container">
                    {isDrawing && <CancelDrawButton onCancel={handleCancelDraw} />}
                    {editMode && selectedFeature && (
                        <EditController
                            map={map}
                            editMode={editMode}
                            selectedFeature={selectedFeature}
                            featureSource={featureSource}
                        />
                    )}
                    <MapComponent
                        setMap={setMap}
                        layers={[osmLayer, satelliteLayer, featureLayer, unionLayer, selectionLayer, wktSearchLayer]}
                    />
                    <MapModeSwitcher currentMode={mapMode} onModeChange={handleMapModeChange} />
                    <LayerSwitcher
                        visibleTypes={visibleTypes}
                        onTypeToggle={handleTypeToggle}
                        visibleCategories={visibleCategories}
                        onCategoryToggle={handleCategoryToggle}
                        allCategories={ALL_CATEGORIES}
                    />                </div>
                {isListVisible && (
                    <FeatureList
                        features={featuresToDisplay}
                        totalRecords={displayTotalRecords}
                        onFeatureSelect={handleFeatureSelect}
                        searchTerm={searchTerm}
                        onSearchChange={debouncedSearch}
                        onWKTSearch={handleWKTSearch}
                        selectedType={selectedType}
                        onTypeChange={handleTypeChange}
                        selectedCategory={selectedCategory}
                        onCategoryChange={handleCategoryChange}
                        onClearSelection={clearSelection}
                        isSelectionActive={!!selectionFilter}
                        isLoading={isLoading}
                        currentPage={currentPage}
                        pageSize={pageSize}
                        onPageChange={handlePageChange}
                    />
                )}
            </div>
            {showAddPopup && <Popup feature={newFeature} onClose={closeAllPopups} onSave={handleSave} geometryType={drawingGeometryType} />}
            {showEditPopup && <EditPopup feature={selectedFeature} onClose={closeAllPopups} onUpdate={handleUpdate} onDeleteRequest={requestDelete} />}
            {showInfoPopup && <InfoPopup feature={selectedFeature} address={popupAddress} onClose={closeAllPopups} onEdit={openEditPopup} pointsInPolygonCount={pointsInPolygonCount} geometryInfo={geometryInfo} map={map} onStartTranslate={handleStartTranslate} onStartModify={handleStartModify} />}
            {confirmation.show && <ConfirmationPopup message={confirmation.message} onConfirm={() => executeDelete(idToDelete)} onCancel={cancelConfirmation} />}

            <ToastContainer
                position="top-left" 
                autoClose={5000}
                hideProgressBar={false}
                newestOnTop={false}
                closeOnClick
                rtl={false}
                pauseOnFocusLoss
                draggable
                pauseOnHover
                theme="colored"
            />
        </div>
    );
}

export default App;