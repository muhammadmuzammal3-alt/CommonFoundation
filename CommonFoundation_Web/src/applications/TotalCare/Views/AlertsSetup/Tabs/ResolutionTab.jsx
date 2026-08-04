import React, { useState, useEffect } from "react";
import { connect } from "react-redux";
import { toast } from "react-toastify";
import { useTranslation } from "react-i18next";
import LoadingIcon from "mdi-react/LoadingIcon";
import ChevronLeftIcon from "mdi-react/ChevronLeftIcon";
import { Container, Row, Col, Button } from "reactstrap";
import { AvForm } from "availity-reactstrap-validation";
import { customToast, allSharedComponents } from "../../../../../shared";
import { alertsSetupActions } from "../../../Redux/Actions";
import { alertsSetupConstants } from "../../../Constants";
import { GENERIC_CRUD } from "../../../../../system";
import CommunicationChannelComponent from "./AlertTemplate/CommunicationChannelComponent";

//You can extract any shared component needed from here.
const { FormInputWrapper } = allSharedComponents;

const { COMPONENT_NAME } = alertsSetupConstants;
const { CREATE, UPDATE } = GENERIC_CRUD;

const ResolutionTab = (props) => {
  const { t } = useTranslation("common");

  const spinner = React.useCallback(
    (type) =>
      props.spinnerActions.findIndex((f) => f === COMPONENT_NAME + type),
    [props.spinnerActions]
  );

  const [formName, setFormName] = useState("");
  const [formFieldList, setFormFieldList] = useState([]);
  const [sendNotificationInActive, setSendNotificationInActive] =
    useState(false);

  const handleSubmit = (event, values) => {
    const items = props.formState;
    setFormName("");

    let userIds = [];
    let userRolesIds = [];
    let userGroupIds = [];
    let servicePointIds = [];
    let organizationIds = [];
    let globalMessageIds = [];
    let globalCategoryIds = [];
    let servicePointGroupIds = [];

    if (
      formFieldList.some((list) => list.isEnable && list.alertTemplate === null)
    ) {
      customToast(t("please_select_template"), toast.TYPE.ERROR);
      return;
    }

    if (items.users) {
      userIds = items.users.map((x) => x.id);
    }
    if (items.userRoles) {
      userRolesIds = items.userRoles.map((x) => x.id);
    }
    if (items.userGroups) {
      userGroupIds = items.userGroups.map((x) => x.id);
    }
    if (items.organizations) {
      organizationIds = items.organizations.map((x) => x.id);
    }
    if (items.globalMessages) {
      globalMessageIds = items.globalMessages.map((x) => x.id);
    }
    if (items.globalCategories) {
      globalCategoryIds = items.globalCategories.map((x) => x.id);
    }
    if (items.servicePoints) {
      servicePointIds = items.servicePoints.map((x) => x.id);
    }
    if (items.servicePointGroups) {
      servicePointGroupIds = items.servicePointGroups.map((x) => x.id);
    }

    let updatedData = [...items.notification.notificationAlertTemplate];
    // eslint-disable-next-line
    formFieldList.map((x) => {
      if (x.alertTemplate !== null) {
        updatedData.push(x);
      }
    });
    updatedData = updatedData.map((alert) => {
      return {
        alertTemplateId: alert.alertTemplate.id,
        isEnable: alert.isEnable,
        isResolution: alert.isResolution,
      };
    });

    let dataToSend = {
      isActive: items.isActive,
      code: items.code,
      description: items.description,
      organizationIds: organizationIds,
      isAlertActive: items.isAlertActive,

      severityIds: items.severityIds,
      globalMessageIds: globalMessageIds,
      globalCategoryIds: globalCategoryIds,
      opperationalStatusIds: items.opperationalStatusIds,

      servicePointIds: servicePointIds,
      servicePointGroupIds: servicePointGroupIds,

      userIds: userIds,
      userGroupIds: userGroupIds,
      userRolesIds: userRolesIds,
      contactTypesIds: items.contactTypesIds,
      emails: items.emails,
      notification: {
        ...items.notification,
        sendNotificationInActive: sendNotificationInActive,
        notificationAlertTemplate: updatedData,
      },
    };
    // update case
    if (props.model.id) {
      props.updateItem(
        props.model.id,
        { ...props.model, ...dataToSend },
        props.gridState
      );
    } //add case
    else {
      props.addItem({ ...dataToSend }, props.gridState);
    }
  };

  useEffect(() => {
    if (formFieldList.length === 0 && props.allCommunicationChannel) {
      const channels = [];
      props.allCommunicationChannel.forEach((c) => {
        channels.push({
          communicationChannelId: c.id,
          commnunicationChannelName: c.name,
          alertTemplateId: null,
          alertTemplate: null,
          isEnable: false,
          isResolution: true,
        });
      });
      setFormFieldList(channels);
    }
    // eslint-disable-next-line
  }, [props.allCommunicationChannel]);

  useEffect(() => {
    setSendNotificationInActive(
      props.formState.notification.sendNotificationInActive
    );
    if (
      formFieldList.length > 1 &&
      props.formState.notification.notificationAlertTemplate.length > 0
    ) {
      const list = [...formFieldList];
      props.formState.notification.notificationAlertTemplate.forEach((x) => {
        if (x.alertTemplate) {
          const itemIndex = list.findIndex(
            (f) =>
              f.communicationChannelId ===
              x.alertTemplate.communicationChannelId
          );

          if (itemIndex !== -1 && x.isResolution) {
            list[itemIndex].communicationChannelId =
              x.alertTemplate.communicationChannelId;
            list[itemIndex].alertTemplateId = x.alertTemplateId;
            list[itemIndex].alertTemplate = x.alertTemplate;
            list[itemIndex].isEnable = x.isEnable;
          }
        }
      });

      if (formFieldList.length > 1 && props.allTemplates.length > 0) {
        list.forEach((x, i) => {
          if (x.alertTemplate) {
            const isTemplate = props.allTemplates.some(
              (f) => f.id === x.alertTemplate.id
            );
            if (isTemplate) {
              list[i].communicationChannelId =
                x.alertTemplate.communicationChannelId;
              list[i].alertTemplateId = x.alertTemplateId;
              list[i].alertTemplate = x.alertTemplate;
              list[i].isEnable = x.isEnable;
            } else {
              list[i].communicationChannelId =
                x.alertTemplate.communicationChannelId;
              list[i].alertTemplateId = null;
              list[i].alertTemplate = null;
              list[i].isEnable = false;
            }
          }
        });
      }

      setFormFieldList(list);
    }
    // eslint-disable-next-line
  }, [props.model, props.formState]);

  return (
    <Container>
      <Row>
        <Col>
          <AvForm
            id="resolutionForm"
            className="form"
            onValidSubmit={(event, values) => {
              if (formName === "resolutionForm") handleSubmit(event, values);
            }}
          >
            <div className="tab__height row m-0 tabs_scrollable">
              <FormInputWrapper label="">
                <label
                  className="toggle-btn ml-0 mb-2"
                  htmlFor="sendNotificationInActive_toggle"
                >
                  <span className="toggle__label mr-0">
                    {t("alerts_setup_send_notification_inactive")}
                  </span>
                  <input
                    className="toggle-btn__input"
                    type="checkbox"
                    name="sendNotificationInActive_toggle"
                    id="sendNotificationInActive_toggle"
                    checked={sendNotificationInActive}
                    onChange={() =>
                      setSendNotificationInActive(!sendNotificationInActive)
                    }
                    disabled={props.model.disabled}
                  />
                  <span className="toggle-btn__input-label switch__button ml-3 mr-3" />
                </label>
              </FormInputWrapper>
              <CommunicationChannelComponent
                {...props}
                name="resolution"
                setFormName={setFormName}
                formFieldList={formFieldList}
                setFormFieldList={setFormFieldList}
                required={sendNotificationInActive ? false : true}
              />
            </div>
          </AvForm>
          <hr />
          <div className="tabs_spinner">
            <Button
              type="button"
              color="success"
              className="icon btn btn-prev btn-success btn-sm pull-left"
              onClick={props.previousStep}
              disabled={props.model.disabled}
            >
              <p>
                <ChevronLeftIcon /> {t("previous")}
              </p>
            </Button>
            {spinner(CREATE + UPDATE) > -1 ? (
              <div className="text-center mr-3">
                <div className="spinner">
                  <LoadingIcon />
                </div>
              </div>
            ) : (
              <Button
                type="submit"
                color="success"
                form="resolutionForm"
                className="btn btn-submit btn-success btn-sm pull-right"
                disabled={props.model.disabled}
                onClick={() => setFormName("resolutionForm")}
              >
                {props.model.id ? t("update") : t("submit")}
              </Button>
            )}
          </div>
        </Col>
      </Row>
    </Container>
  );
};

// Mapping the component's props to the reducer's state
const mapStateToProps = (state) => {
  return {
    formState: state.alertsSetup.formState,
    spinnerActions: state.system.spinnerActions,
    allTemplates: state.alertsSetup.allTemplates,
    allCommunicationChannel: state.alertTemplates.allCommunicationChannel,
  };
};

// Mapping the component's props to the related actions
const mapDispatchToProps = (dispatch) => {
  return {
    addItem: (data, gridState) =>
      dispatch(alertsSetupActions.addItem(data, gridState)),
    updateItem: (id, data, gridState) =>
      dispatch(alertsSetupActions.updateItem(id, data, gridState)),
  };
};

//mapping actions via props
export default connect(mapStateToProps, mapDispatchToProps)(ResolutionTab);
