export interface ResultModel<T> {
  isSuccess: boolean;
  message: string;
  data: T | null;
}

export interface CurrentUser {
  id: number;
  name: string;
  email: string;
  role: 'Admin' | 'Requester';
}

export interface RequestSummary {
  id: number;
  requesterName: string;
  regionName: string;
  siteName: string;
  buildingName: string;
  startDateTime: string;
  endDateTime: string;
  status: 'Submitted' | 'Accepted' | 'Rejected';
  createdAt: string;
}

export interface RequestDetail extends RequestSummary {
  requesterEmail: string;
  costCode: string;
  budgetHolderName: string;
  budgetHolderEmail: string;
  sinkRequired: boolean;
  clinicalCouchRequired: boolean;
  additionalRequirements: string | null;
  processedByName: string | null;
  processedAt: string | null;
}

export interface CreateRequest {
  costCode: string;
  budgetHolderName: string;
  budgetHolderEmail: string;
  buildingId: number;
  startDateTime: string;
  endDateTime: string;
  sinkRequired: boolean;
  clinicalCouchRequired: boolean;
  additionalRequirements: string | null;
  termsAccepted: boolean;
}

export interface LocationItem {
  id: number;
  name: string;
}