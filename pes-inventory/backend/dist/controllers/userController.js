import * as userService from "../services/userService.js";
export const createUser = async (req, res) => {
    const { Fullname, EmployeeNumber, Role, Password } = req.body;
    if (!Fullname || !EmployeeNumber || !Role || !Password) {
        return res.status(400).send("Missing required fields");
    }
    try {
        await userService.createUser({ Fullname, EmployeeNumber, Role, Password });
        res.status(201).send("User created");
    }
    catch (err) {
        console.error("SQL error", err);
        res.status(500).send("Database error");
    }
};
export const updateUser = async (req, res) => {
    const { UserID } = req.params;
    if (!UserID)
        return res.status(400).send("Missing UserID");
    const userIDNum = parseInt(UserID, 10);
    const { Fullname, EmployeeNumber, Role, Password } = req.body;
    if (isNaN(userIDNum)) {
        return res.status(400).send("Invalid UserID");
    }
    if (!Fullname || !EmployeeNumber || !Role || !Password) {
        return res.status(400).send("Missing required fields");
    }
    try {
        const rowsAffected = await userService.updateUser(userIDNum, { Fullname, EmployeeNumber, Role, Password });
        if (rowsAffected === 0) {
            return res.status(404).send("User not found");
        }
        res.status(200).send("User updated successfully");
    }
    catch (err) {
        console.error("SQL server error:", err);
        res.status(500).send("Database Error");
    }
};
export const getAllUsers = async (_req, res) => {
    console.log("getAllUsers hit!");
    try {
        const users = await userService.getAllUsers();
        res.json(users);
    }
    catch (err) {
        console.error(err);
        res.status(500).send("server error");
    }
};
export const getUserById = async (req, res) => {
    const { UserID } = req.params;
    if (!UserID)
        return res.status(400).send("Missing UserID");
    const userIDNum = parseInt(UserID, 10);
    if (isNaN(userIDNum)) {
        return res.status(400).send("Invalid UserID");
    }
    try {
        const user = await userService.getUserById(userIDNum);
        if (!user) {
            return res.status(404).send("User not found");
        }
        res.json(user);
    }
    catch (err) {
        console.error("SQL server error:", err);
        res.status(500).send("Database Error");
    }
};
export const loginUser = async (req, res) => {
    console.log("Login route hit");
    const { Password } = req.body;
    try {
        const user = await userService.findUserByPassword(Password);
        if (!user) {
            return res.status(401).json({ message: "Invalid credentials" });
        }
        res.json({
            message: "Login successful",
            user,
        });
    }
    catch (err) {
        console.error("DB error", err);
        res.status(500).json({ message: "Internal server error" });
    }
};
//# sourceMappingURL=userController.js.map