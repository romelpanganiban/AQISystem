import sql from "mssql";
import type { User } from "../models/User.js";
export declare const createUser: (user: User) => Promise<void>;
export declare const updateUser: (userID: number, user: User) => Promise<number | undefined>;
export declare const getAllUsers: () => Promise<sql.IRecordSet<any>>;
export declare const getUserById: (userID: number) => Promise<any>;
export declare const findUserByPassword: (password: string) => Promise<any>;
//# sourceMappingURL=userService.d.ts.map