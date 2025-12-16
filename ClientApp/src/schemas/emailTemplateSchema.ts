import { z } from "zod";

export const emailTemplateSchema = z
  .object({
    type: z
      .preprocess(
        (val) => (val === "" || val == null ? undefined : Number(val)),
        z.number().int()
      )
      .refine((val) => val !== undefined && val >= 1, {
        message: "Type is required",
      }),
    subject: z.string().min(1, "Subject is required"),
    body: z.preprocess((val) => {
      if (
        typeof val === "string" &&
        val.replace(/<(.|\n)*?>/g, "").trim() === ""
      ) {
        return "";
      }
      return val;
    }, z.string().min(1, "Body is required")),
    recordStatus: z.preprocess(
      (val) => (val === "" || val == null ? false : Boolean(val)),
      z.boolean()
    ),
  })
  .strict();

export type EmailTemplateData = z.infer<typeof emailTemplateSchema>;
