import axios from 'axios';

const API_URL = 'http://localhost:5158/api/Point';

export const getAllPoints = (pageNumber = 1, pageSize = 10, searchTerm = '', selectedType = 'all', selectedCategory = 'all') => {
    let url = `${API_URL}/GetAllPoints?pageNumber=${pageNumber}&pageSize=${pageSize}`;
    if (searchTerm) {
        url += `&searchTerm=${searchTerm}`;
    }
    if (selectedType && selectedType !== 'all') {
        url += `&selectedType=${selectedType}`;
    }
    if (selectedCategory && selectedCategory !== 'all') {
        url += `&selectedCategory=${selectedCategory}`;
    }
    return axios.get(url);
};

export const getAllMapPoints = () => {
    return axios.get(`${API_URL}/GetAllMapPoints`);
};

export const addPoint = (pointData) => {
    const formData = new FormData();
    formData.append('Name', pointData.name);
    formData.append('WKT', pointData.wkt);
    formData.append('ImageFile', pointData.imageFile);
    formData.append('Category', pointData.category);

    return axios.post(`${API_URL}/AddPoint`, formData);
};

export const updatePoint = async (id, pointData) => {
    const formData = new FormData();
    formData.append('Name', pointData.name);
    formData.append('WKT', pointData.WKT);
    formData.append('Category', pointData.category); 

    if (pointData.imageFile) {
        formData.append('ImageFile', pointData.imageFile);
    }

    try {
        const response = await axios.post(`${API_URL}/UpdatePoint/${id}`, formData);
        return response; 
    } catch (error) {
        if (error.response && error.response.data && error.response.data.errors && error.response.data.errors.length > 0) {
            throw new Error(error.response.data.errors[0]);
        }
        throw new Error('Veri güncellenirken bir sunucu hatasý oluþtu.');
    }
};

export const deletePoint = (id) => {
    return axios.delete(`${API_URL}/DeletePoint/${id}`);
};

const pointService = {
    getAllPoints,
    getAllMapPoints,
    addPoint,
    updatePoint,
    deletePoint
};

export default pointService;