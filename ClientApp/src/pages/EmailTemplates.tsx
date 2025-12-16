"use client";

import { useEffect, useRef, useState } from "react";
import { useSearchParams } from "react-router-dom";
import type { EmailTemplateData } from "@/schemas/emailTemplateSchema";
import type { EmailTemplate } from "@/types/email-template";
import type { Action, Column } from "@/components/common/Table";
import EmailTemplateForm, { type EmailTemplateFormRef } from "@/components/forms/EmailTemplateForm";
import Table from "@/components/common/Table";
import EditIcon from "@/components/icons/EditIcon";
import DeleteIcon from "@/components/icons/DeleteIcon";
import { useStore } from "@/store/appStore";
import { API_ENDPOINTS } from "@/lib/api";
import axiosInstance from "@/lib/axios";
import { useToast } from "@/context/ToastContext";
import AppDialog from "@/components/common/Dialog";
import DeleteConfirmation from "@/components/common/DeleteConfirmation";
import DeleteConfirmationIcon from "@/components/common/DeleteConfirmationIcon";
import { Button } from "@/components/common/Button";
import { useApiError } from "@/hooks/useApiError";
import { ErrorBoundary } from "@/components/common/ErrorBoundary";

type DialogMode = "add" | "edit" | "delete";

interface DialogConfig {
  mode: DialogMode;
  emailTemplate?: Partial<EmailTemplateData> | null;
  emailTemplateId?: number | null;
}

const columns: Column<EmailTemplate>[] = [
  {
    key: "type",
    label: "Type",
    render: (x) => (x.type === 1 ? "Invitation" : "Reset Password"),
  },
  { key: "subject", label: "Subject" },
  { key: "actions", label: "", cellClassName: "max-w-[100px] !text-center" },
];

const EmailTemplates: React.FC = () => {
  const formRef = useRef<EmailTemplateFormRef>(null);
  const { showToast } = useToast();
  const token = useStore((state) => state.token);
  const { handleError } = useApiError();

  const [searchParams, setSearchParams] = useSearchParams();
  const [totalPages, setTotalPages] = useState(1);

  const [currentPage, setCurrentPage] = useState(
    Number(searchParams.get("page")) || 1
  );
  const [rowsPerPage, setRowsPerPage] = useState(
    Number(searchParams.get("rows")) || 10
  );
  const [search, setSearch] = useState(searchParams.get("search") || "");
  const [statusFilter, setStatusFilter] = useState<"Active" | "InActive">(
    (searchParams.get("status") as "Active" | "InActive") || "Active"
  );

  const [emailTemplates, setEmailTemplates] = useState<EmailTemplate[]>([]);
  const [isSubmitting, setIsSubmitting] = useState(false);
  const [isFetchingData, setIsFetchingData] = useState(false);

  const [dialog, setDialog] = useState<DialogConfig | null>(null);

  const openDialog = (
    mode: DialogMode,
    emailTemplate?: Partial<EmailTemplateData> | null,
    emailTemplateId?: number | null
  ) => {
    setDialog({ mode, emailTemplate, emailTemplateId });
  };

  const closeDialog = () => setDialog(null);

  const actions: Action<EmailTemplate>[] = [
    {
      type: "edit",
      icon: <EditIcon />,
      label: "Edit Email Template",
      handler: (row) => {
        const found = emailTemplates.find((x) => x.id === row.id);
        if (found) {
          const emailTemplateData: Partial<EmailTemplateData> = {
            type: found.type,
            body: found.body ?? "",
            subject: found.subject,
            recordStatus: found.recordStatus === "Active",
          };
          openDialog("edit", emailTemplateData, row.id);
        }
      },
    },
    {
      type: "delete",
      icon: <DeleteIcon />,
      label: "Delete Email Template",
      handler: (row) => {
        openDialog("delete", null, row.id);
      },
      visible: (_template, filter) => filter === "Active",
    },
  ];

  const handleSave = async (data: EmailTemplateData) => {
    const isEditMode = dialog?.mode === "edit";
    const requestBody = {
      ...(isEditMode && { id: dialog?.emailTemplateId }),
      type: data.type,
      body: data.body,
      subject: data.subject,
      recordStatus: data.recordStatus ? "Active" : "InActive",
    };

    try {
      setIsSubmitting(true);
      await axiosInstance.post(API_ENDPOINTS.EMAIL_TEMPLATE.ADD_OR_UPDATE, requestBody);
      setIsSubmitting(false);
      await getEmailTemplates();
      closeDialog();
      showToast(
        `Email template ${isEditMode ? "updated" : "added"} successfully.`,
        "success"
      );
    } catch (err) {
      setIsSubmitting(false);
      handleError(err);
    }
  };

  const deleteEmailTemplate = async (id: number) => {
    try {
      setIsSubmitting(true);
      await axiosInstance.delete(API_ENDPOINTS.EMAIL_TEMPLATE.DELETE(id));
      setIsSubmitting(false);
      await getEmailTemplates();
      closeDialog();
      showToast("Email template deleted successfully.", "success");
    } catch (err) {
      setIsSubmitting(false);
      handleError(err);
    }
  };

  const renderDialogContent = () => {
    if (!dialog) return null;

    switch (dialog.mode) {
      case "add":
      case "edit":
        return (
          <EmailTemplateForm
            ref={formRef}
            defaultValues={dialog.emailTemplate ?? undefined}
            mode={dialog.mode}
            onSubmit={handleSave}
          />
        );
      case "delete":
        return (
          <DeleteConfirmation message="Are you sure you want to delete this email template?" />
        );
      default:
        return null;
    }
  };

  const renderDialogFooter = () => {
    if (!dialog) return null;

    if (dialog.mode === "delete") {
      return (
        <div className="!flex !items-center !justify-center !gap-4">
          <Button
            type="button"
            onClick={closeDialog}
            className="dark-btn uppercase w-[150px] h-[45px]"
          >
            Cancel
          </Button>
          <Button
            type="button"
            onClick={async () => {
              if (dialog.emailTemplateId) {
                await deleteEmailTemplate(dialog.emailTemplateId);
              }
            }}
            className="px-4 py-1.5 w-24 rounded-medium !bg-red-600 !text-white hover:!bg-red-700 !transition-colors before:bg-red-900"
            loading={isSubmitting}
          >
            Delete
          </Button>
        </div>
      );
    }

    return (
      <div className="flex justify-center gap-5">
        <Button
          type="button"
          className="dark-btn uppercase w-[150px] h-[45px]"
          onClick={closeDialog}
        >
          Cancel
        </Button>
        <Button
          type="button"
          className="primary-btn uppercase w-[150px] h-[45px]"
          onClick={() => formRef.current?.submit()}
          loading={isSubmitting}
        >
          Save
        </Button>
      </div>
    );
  };

  useEffect(() => {
    const params: Record<string, string> = {};
    if (currentPage > 1) params.page = String(currentPage);
    if (rowsPerPage !== 10) params.rows = String(rowsPerPage);
    if (search) params.search = search;
    if (statusFilter) params.status = statusFilter;

    setSearchParams(params, { replace: true });
  }, [currentPage, rowsPerPage, search, statusFilter, setSearchParams]);

  useEffect(() => {
    if (!token?.token) return;
    if (search.length === 0 || search.length > 2) {
      getEmailTemplates();
    }
  }, [token, currentPage, rowsPerPage, search, statusFilter]);

  const getEmailTemplates = async () => {
    try {
      const payload = {
        searchString: search,
        status: statusFilter || "Active",
        pagination: {
          pageNumber: currentPage,
          pageSize: rowsPerPage,
        },
      };
      setIsFetchingData(true);
      const response = await axiosInstance.post(API_ENDPOINTS.EMAIL_TEMPLATE.LIST, payload, {
        headers: { Authorization: `Bearer ${token?.token}` },
      });
      setEmailTemplates(response.data.data || []);
      setTotalPages(response.data.totalPages);
      setIsFetchingData(false);
    } catch (err) {
      setIsFetchingData(false);
      handleError(err);
    }
  };

  return (
    <div className="content-wrapper">
      <Table<EmailTemplate>
        columns={columns}
        data={emailTemplates}
        actions={actions}
        addButtonLabel="Add Email Template"
        searchValue={search}
        loading={isFetchingData}
        onAdd={() => openDialog("add")}
        onSearch={(val) => {
          setSearch(val);
          setCurrentPage(1);
        }}
        onFilterChange={(filter) => {
          setStatusFilter(filter);
          setCurrentPage(1);
        }}
        defaultFilter={statusFilter}
        pagination={{
          currentPage,
          rowsPerPage,
          totalPages,
          onPageChange: setCurrentPage,
          onRowsPerPageChange: (rows) => {
            setRowsPerPage(rows);
            setCurrentPage(1);
          },
        }}
      />

      {/* Add/Edit/Delete Dialog */}
      <ErrorBoundary>
        <AppDialog
          open={!!dialog}
          onOpenChange={closeDialog}
          title={
            dialog?.mode === "add"
              ? "Add Email Template"
              : dialog?.mode === "edit"
              ? "Update Email Template"
              : "Delete Email Template"
          }
          dialogClassName={dialog?.mode === "delete" ? "!max-w-md !w-full" : "max-w-[900px] w-full"}
          headerClassName={dialog?.mode === "delete" ? "px-10 pt-8 text-center" : ""}
          bodyClass={dialog?.mode === "delete" ? "!px-10 !mt-7" : ""}
          icon={dialog?.mode === "delete" ? <DeleteConfirmationIcon /> : undefined}
          footerClassName={dialog?.mode === "delete" ? "!px-10 !pb-8 !pt-5" : ""}
          footer={renderDialogFooter()}
        >
          {renderDialogContent()}
        </AppDialog>
      </ErrorBoundary>
    </div>
  );
};

export default EmailTemplates;
