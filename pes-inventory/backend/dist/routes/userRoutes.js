import { Router } from "express";
import * as userController from "../controllers/userController.js";
const router = Router();
router.post("/Users", userController.createUser);
router.put("/Users/:UserID", userController.updateUser);
router.get("/Users", userController.getAllUsers);
router.put("/Users/:UserID", userController.getUserById);
router.post("/login", userController.loginUser);
export default router;
//# sourceMappingURL=userRoutes.js.map