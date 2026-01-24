export interface User {
  id: number
  email: string
  firstName: string
  lastName: string
  userType: 'Employer' | 'Candidate'
  createdAt: string
  isActive: boolean
}

export interface Job {
  id: number
  title: string
  description: string
  location: string
  salaryRange?: string
  jobType: string
  requiredSkills?: string[]
  companyName?: string
  postedDate: string
  viewCount: number
  isActive: boolean
}

export interface Company {
  id: number
  name: string
  description?: string
  website?: string
  location: string
  logo?: string
  employeeCount: number
  industry?: string
  createdAt: string
}

export interface Application {
  id: number
  jobPostingId: number
  candidateId: number
  status: 'Received' | 'Reviewing' | 'Accepted' | 'Rejected'
  coverLetter?: string
  applicationDate: string
  reviewedDate?: string
}

export interface CandidateProfile {
  id: number
  userId: number
  resumeUrl?: string
  skills?: string[]
  experience?: string
  education?: string
  phoneNumber?: string
  bio?: string
  updatedAt: string
}

export interface SavedJob {
  id: number
  candidateId: number
  jobPostingId: number
  savedDate: string
  jobTitle?: string
  companyName?: string
}

export interface AuthResponse {
  success: boolean
  message: string
  token?: string
  user?: User
}

export interface PaginatedResponse<T> {
  data: T[]
  pageNumber: number
  pageSize: number
  totalRecords: number
  totalPages: number
}