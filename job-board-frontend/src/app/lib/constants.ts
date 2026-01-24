export const API_URL = process.env.NEXT_PUBLIC_API_URL || 'http://localhost:5000/api';


//other api url
export  const API_ENDPOINTS = {
    //auth
    LOGIN: `${API_URL}/auth/login`,
    REGISTER: `${API_URL}/auth/register`,

    //jobs
  JOBS: `${API_URL}/jobpostings`,
  JOB_DETAIL: (id: number) => `${API_URL}/jobpostings/${id}`,
  SEARCH_JOBS: `${API_URL}/jobpostings/search`,
  TRENDING_JOBS: `${API_URL}/jobpostings/trending/jobs`,
  
  // Companies
  COMPANIES: `${API_URL}/companies`,
  COMPANY_DETAIL: (id: number) => `${API_URL}/companies/${id}`,
  MY_COMPANY: `${API_URL}/companies/employer/my-company`,
  
  // Applications
  APPLICATIONS: `${API_URL}/applications`,
  MY_APPLICATIONS: (candidateId: number) => `${API_URL}/applications/candidate/${candidateId}`,
  JOB_APPLICATIONS: (jobId: number) => `${API_URL}/applications/job/${jobId}`,
  
  // Saved Jobs
  SAVED_JOBS: `${API_URL}/savedjobs`,


// Candidate Profile
  CANDIDATE_PROFILE: `${API_URL}/candidateprofiles`,

}