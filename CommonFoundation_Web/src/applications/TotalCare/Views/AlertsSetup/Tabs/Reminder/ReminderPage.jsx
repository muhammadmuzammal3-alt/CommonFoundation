import React, { useState, useEffect } from "react";
import { connect } from "react-redux";
import { useTranslation } from "react-i18next";
import { Container, Row, Col, Button, ButtonGroup } from "reactstrap";
import ReminderForm from "./ReminderForm";
import {
  GLOBAL_TABLE_ACTIONS,
  SCREEN_ELEMENT_TYPES,
} from "../../../../../../system";
import { headerTitle, allSharedComponents } from "../../../../../../shared";
import { systemActions, alertsSetupActions } from "../../../../Redux/Actions";

//You can extract any shared component needed from here.
const { DragableModal, ReactTableWithoutPagination, Protect } =
  allSharedComponents;

const defaultFormState = {
  description: "",
  enableReminder: true,
  reminderAfterTrigger: "",
  enableRecurrent: false,
  recurrentTime: "",
  alertWorkingScheduleId: 1,
  users: [],
  userRoles: [],
  userGroups: [],
  contactTypesIds: [],
  emails: "",
  reminderAlertTemplate: [],
};

const ReminderPage = (props) => {
  //Used for translation of key words.
  const { t } = useTranslation("common");

  const [modal, setModal] = useState(false);
  const [formFieldList, setFormFieldList] = useState([]);
  const [formModel, setFormModel] = useState(defaultFormState);

  const toggle = (flag) => {
    if (flag) {
      setFormModel({ ...defaultFormState, contactTypesIds: [] });
      const channels = [];
      props.allCommunicationChannel.forEach((c) => {
        channels.push({
          communicationChannelId: c.id,
          commnunicationChannelName: c.name,
          alertTemplateId: null,
          alertTemplate: null,
          isEnable: false,
        });
      });
      setFormFieldList(channels);
    }
    setModal(!modal);
  };

  const gridConfiguration = {
    edit: true,
    duplicate: true,
    view: false,
    remove: true,
    contactDelete: true,
    actionColumn: true,
    checkboxColumn: false,
  };

  const tableHeaders = [
    {
      Header: "alerts_setup_reminder_description",
      accessor: "description",
    },
    {
      Header: "alerts_setup_reminder_time_from_event",
      accessor: "reminderAfterTrigger",
      Cell: ({ value }) => (value ? `${value} min` : ""),
    },
    {
      Header: "alerts_setup_reminder_recurrence",
      accessor: "enableRecurrent",
      Cell: ({ value }) => (value ? t("yes") : t("no")),
    },
    {
      Header: "alerts_setup_reminder_recurrence_frequency",
      accessor: "recurrentTime",
      Cell: ({ value }) => (value ? `${value} min` : ""),
    },
    {
      id: "enableReminder",
      Header: "alerts_setup_reminder_status",
      accessor: "enableReminder",
      Cell: ({ value }) => (value ? t("active") : t("inactive")),
    },
  ];

  const getColumnData = (data, action) => {
    if (action === GLOBAL_TABLE_ACTIONS.EDIT) {
      //Edit Case
      props.getReminderModalDataById(data.id);
      setFormModel(data);
    }
    if (action === GLOBAL_TABLE_ACTIONS.DUPLICATE) {
      const { id, ...object } = data;
      props.getReminderModalDataById(id);
      setFormModel(object);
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
        });
      });
      setFormFieldList(channels);
    }
    // eslint-disable-next-line
  }, [props.allCommunicationChannel]);

  // set Modal Data
  useEffect(() => {
    if (props.reminderModalData !== null) {
      toggle(true);
      if ("id" in formModel) {
        // edit case
        setFormModel(props.reminderModalData);
      } else {
        // duplicate case
        const { id, ...object } = props.reminderModalData;
        setFormModel(object);
      }
      props.setReminderModalData(null);
    }
    // eslint-disable-next-line
  }, [props.reminderModalData]);

  //Used to close Form  Modal automatically on successfully submit.
  useEffect(() => {
    if (!props.isDeleteModalCloseValue) {
      setModal(false);
    }
    props.isDeleteModalClose(true);
    //eslint-disable-next-line
  }, [props.isDeleteModalCloseValue]);

  return (
    <Container>
      <Row>
        <Col>
          <div className="table react-table table-striped table-hover reminder-tab-table">
            <div className="">
              <div className="row m-0">
                <div className="col p-0">
                  <ButtonGroup className="pull-right">
                    <Protect
                      itemType={SCREEN_ELEMENT_TYPES.FIELD}
                      itemName="btn_addContact"
                    >
                      <Button
                        disabled={props.model.disabled}
                        color="success"
                        onClick={() => {
                          toggle(true);
                        }}
                      >
                        <i className="fa  fa-plus" />
                      </Button>
                    </Protect>
                  </ButtonGroup>
                </div>
              </div>
              <Protect
                itemType={SCREEN_ELEMENT_TYPES.TABLE}
                itemName="grid_Reminder"
              >
                <ReactTableWithoutPagination
                  disabled={props.model.disabled}
                  getData={getColumnData}
                  columns={[...tableHeaders]}
                  data={[...props.formState.reminders]}
                  tableConfiguration={gridConfiguration}
                  itemName=""
                />
              </Protect>
            </div>
          </div>
        </Col>
      </Row>
      <DragableModal
        classHandle="handle"
        size="lg"
        toggle={toggle}
        modal={modal}
        headerTitle={headerTitle(
          "reminder",
          formModel.description,
          formModel.id,
          formModel.disabled
        )}
      >
        <ReminderForm
          {...props}
          formModel={formModel}
          formFieldList={formFieldList}
          setFormFieldList={setFormFieldList}
        />
      </DragableModal>
    </Container>
  );
};

// Mapping the component's props to the reducer's state
const mapStateToProps = (state) => ({
  formState: state.alertsSetup.formState,
  reminderModalData: state.alertsSetup.reminderModalData,
  allCommunicationChannel: state.alertTemplates.allCommunicationChannel,
  isDeleteModalCloseValue: state.system.isDeleteModalCloseValue,
});

// Mapping the component's props to the related actions
const mapDispatchToProps = (dispatch) => ({
  getReminderModalDataById: (id) =>
    dispatch(alertsSetupActions.getReminderModalDataById(id)),
  setReminderModalData: (data) =>
    dispatch(alertsSetupActions.setReminderModalData(data)),
  isDeleteModalClose: (flag) =>
    dispatch(systemActions.isDeleteModalClose(flag)),
});

// mapping actions via props
export default connect(mapStateToProps, mapDispatchToProps)(ReminderPage);
