import sql from "mssql";
import dbConfig from "../config/dbConfig.js";
import type { User } from "../models/User.js";

export const createUser = async (user: User) => {
  const pool = await sql.connect(dbConfig);
  await pool.request()
    .input("Fullname", sql.VarChar, user.Fullname)
    .input("EmployeeNumber", sql.Int, user.EmployeeNumber)
    .input("Role", sql.VarChar, user.Role)
    .input("Password", sql.VarChar, user.Password)
    .query(`
      INSERT INTO Accounts (Fullname, EmployeeNumber, Role, Password)
      VALUES (@Fullname, @EmployeeNumber, @Role, @Password)
    `);
};

export const updateUser = async (userID: number, user: User) => {
  const pool = await sql.connect(dbConfig);
  const result = await pool.request()
    .input("UserID", sql.Int, userID)
    .input("Fullname", sql.VarChar, user.Fullname)
    .input("EmployeeNumber", sql.Int, user.EmployeeNumber)
    .input("Role", sql.VarChar, user.Role)
    .input("Password", sql.VarChar, user.Password)
    .query(`
      UPDATE Accounts
      SET Fullname = @Fullname, EmployeeNumber = @EmployeeNumber, Role = @Role, Password = @Password
      WHERE UserID = @UserID
    `);
  return result.rowsAffected[0];
};

export const getAllUsers = async () => {
  const pool = await sql.connect(dbConfig);
  const result = await pool.request().query("SELECT * FROM Accounts");
  return result.recordset;
};

export const getUserById = async (userID: number) => {
  const pool = await sql.connect(dbConfig);
  const result = await pool.request()
    .input("UserID", sql.Int, userID)
    .query("SELECT * FROM Accounts WHERE UserID = @UserID");
  return result.recordset[0]; // undefined if not found
};

export const findUserByPassword = async (password: string) => {
  const pool = await sql.connect(dbConfig);
  const result = await pool.request()
    .input("Password", sql.VarChar, password)
    .query("SELECT UserID, Role FROM Accounts WHERE Password = @Password");
  return result.recordset[0];
};