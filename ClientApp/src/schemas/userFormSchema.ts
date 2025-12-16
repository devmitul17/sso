import { z } from "zod";
import type { UserApp } from "@/types/user-app";
import type { AppGroup } from "@/types/app-group";
import type { Role } from "@/types/User";

export type UserFormData = {
  userName: string;
  email: string;
  phoneNumber: string;
  role?: string; // always roleId from API
  userApp: number[];
  userAppGroup: number[];
  recordStatus?: boolean;
  twoFectorAuth?: boolean;
  password?: string;
  confirmPassword?: string;
};

export type UpdateUserFormData = Omit<
  UserFormData,
  "password" | "confirmPassword"
>;

export const baseUserSchema = z.object({
  userName: z.string().min(1, "Full name is required"),
  email: z.string().email("Invalid email"),
  phoneNumber: z.string().min(10, "Phone number is required"),
  role: z.string().uuid().optional(), // roleId as string UUID
  userApp: z.array(z.number()),
  userAppGroup: z.array(z.number()),
  recordStatus: z.boolean().default(true),
  twoFectorAuth: z.boolean().default(false),
});

// -----------------------------
// Dynamic validator
// -----------------------------
export function buildUserFormSchema(
  apps: UserApp[],
  groups: AppGroup[],
  roles: Role[]
) {
  const groupToApp: Record<number, number> = {};
  groups.forEach((g) => {
    if (Array.isArray(g.options)) {
      g.options.forEach((opt) => {
        groupToApp[opt.value] = g.id;
      });
    }
  });

  return baseUserSchema.superRefine((data, ctx) => {
    const selectedRole = roles.find((r) => r.id === data.role);
    const roleName = selectedRole?.name?.toLowerCase();

    if (roleName === "user") {
      // Must have at least one app
      if (data.userApp.length === 0) {
        ctx.addIssue({
          path: ["userApp"],
          code: z.ZodIssueCode.custom,
          message: "Select at least one app for User role",
        });
      }

      // Must have at least one group
      if (data.userAppGroup.length === 0) {
        ctx.addIssue({
          path: ["userAppGroup"],
          code: z.ZodIssueCode.custom,
          message: "Select at least one group for User role",
        });
      }

      if (data.userApp.length > 0) {
        data.userApp.forEach((appId) => {
          const appGroups = groups.filter((g) => g.id === appId);
          const groupIds = appGroups.flatMap((g) =>
            Array.isArray(g.options) ? g.options.map((opt) => opt.value) : []
          );

          const hasGroupSelected = data.userAppGroup.some((g) =>
            groupIds.includes(g)
          );

          if (!hasGroupSelected) {
            const appName =
              apps.find((a) => a.id === appId)?.name || `App ID ${appId}`;
            ctx.addIssue({
              path: ["userAppGroup"],
              code: z.ZodIssueCode.custom,
              message: `At least one group of "${appName}" app must be selected`,
            });
          }
        });
      }

      // Ensure selected groups belong to selected apps
      const groupToApp: Record<number, number> = {};
      groups.forEach((g) => {
        if (Array.isArray(g.options)) {
          g.options.forEach((opt) => {
            groupToApp[opt.value] = g.id; // map groupId -> appId
          });
        }
      });

      data.userAppGroup.forEach((groupId) => {
        const parentAppId = groupToApp[groupId];
        if (!parentAppId || !data.userApp.includes(parentAppId)) {
          ctx.addIssue({
            path: ["userAppGroup"],
            code: z.ZodIssueCode.custom,
            message: `Group ${groupId} does not belong to selected apps`,
          });
        }
      });
    } else {
      // For Admin/other roles → force empty arrays
      data.userApp = [];
      data.userAppGroup = [];
    }
  });
}
