import { request } from "./client";

export const userAPI = {
    getById: (userId) => 
        request(`/User/${userId}`),
    searchUsers: (searchTerm, page, pageSize) => 
        request(`/User/search?SearchTerm=${searchTerm}&page=${page}&pageSize=${pageSize}`),
};