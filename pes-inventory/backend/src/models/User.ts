import dbConfig from "../config/dbConfig.js";

export interface User {
  UserID?: number;
  Fullname: string;
  EmployeeNumber: number;
  Role: string;
  Password: string;
}