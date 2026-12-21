import type { UserRole } from './auth';

export interface Member {
  membershipId: string;
  userId: string;
  organizationId: string;
  fullName: string;
  email: string;
  role: UserRole;
  isActive: boolean;
  isUserActive: boolean;
  joinedAt: string;
  updatedAt: string | null;
}

export const UserRoleValue = {
  Customer: 1,
  Agent: 2,
  Admin: 3,
} as const;

export interface CreateMemberRequest {
  fullName: string;
  email: string;
  password: string;
  role: number;
}

export interface ChangeMemberRoleRequest {
  role: number;
}