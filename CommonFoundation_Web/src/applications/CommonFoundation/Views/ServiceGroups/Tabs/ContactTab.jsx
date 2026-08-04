import React, { useState, useEffect } from "react";
import { toast } from "react-toastify";
import { connect } from "react-redux";
import { useTranslation } from "react-i18next";
import LoadingIcon from "mdi-react/LoadingIcon";
import ChevronLeftIcon from "mdi-react/ChevronLeftIcon";
import { Container, Row, Col, Button, ButtonGroup } from "reactstrap";
import { serviceGroupsConstants } from "../../../Constants";
import {
  headerTitle,
  customToast,
  allSharedComponents,
} from "../../../../../shared";
import {
  GENERIC_CRUD,
  GLOBAL_TABLE_ACTIONS,
  SCREEN_ELEMENT_TYPES,
} from "../../../../../system";
import {
  systemActions,
  serviceGroupsActions,
  contactsActions,
} from "../../../Redux/Actions";
import ContactFormModal from "../Modals/ContactFormModal";

//You can extract any shared component needed from here.
const {
  DragableModal,
  ReactTableContactComponent,
  Protect,
  DeleteAlertModal,
} = allSharedComponents;

const { COMPONENT_NAME } = serviceGroupsConstants;
const { CREATE, UPDATE } = GENERIC_CRUD;

const defaultFormState = {
  name: "",
  email: "",
  mobile: "",
  surname: "",
  telephone: "",
  contactTypes: [],
  organizations: [],
  status: false,
};

let SelectedRows = [];

const ContactTab = (props) => {
  const { t } = useTranslation("common");

  const spinner = React.useCallback(
    (type) =>
      props.spinnerActions.findIndex((f) => f === COMPONENT_NAME + type),
    [props.spinnerActions]
  );

  const [values, setValues] = useState([]);
  const [uniqueValues, setUniqueValues] = useState([]);

  const [modal, setModal] = useState(false);
  const [addModal, setAddModal] = useState(false);
  const [isSelected, setIsSelected] = useState(true);
  const [formModel, setFormModel] = useState(defaultFormState);

  const addModalToggle = (flag) => {
    setAddModal(!addModal);
    setFormModel(defaultFormState);
    if (flag) {
      props.setAssociatedLocations([]);
      props.setAssociatedServicePoints([]);
      props.setAssociatedServicePointGroups([]);
    }
  };

  const [contactDeleteModal, setContactDeleteModal] = useState(false);
  const contactDeleteToggle = (flag) => {
    setContactDeleteModal((prevState) => !prevState);
    if (!contactDeleteModal) {
      props.setSelectedContactId(null);
    }
    if (!flag) {
      setContactDeleteModal(false);
    }
  };
  const contactDeleteHandler = () => {
    props.deleteContact({
      id: props.selectedContactId,
      applyChanges: true,
    });
  };

  const gridConfiguration = {
    edit: true,
    view: false,
    remove: true,
    contactDelete: true,
    actionColumn: true,
    checkboxColumn: false,
  };

  const multiSelectGridConfiguration = {
    edit: false,
    view: false,
    delete: false,
    filter: true,
    actionColumn: false,
    checkboxColumn: true,
  };

  const tableHeaders = [
    {
      Header: "contacts_name",
      accessor: "name",
    },
    {
      Header: "contacts_surname",
      accessor: "surname",
    },
    {
      Header: "contacts_email",
      accessor: "email",
    },
    {
      Header: "contacts_contact_type",
      accessor: "contactTypes",
      filter: "concatenateData",
      Cell: ({ value }) => (value ? value.map((x) => x.name).join(" - ") : ""),
    },
  ];

  const toggle = (flag) => {
    if (flag) setIsSelected(true);
    setModal(!modal);
  };

  const setSelectedRows = (data) => {
    if (isSelected) SelectedRows = data;
  };

  const resetModalData = () => {
    SelectedRows = [];
    setIsSelected(false);
  };

  const getColumnData = (data, action) => {
    if (action === GLOBAL_TABLE_ACTIONS.DELETE) {
      const remainingData = values.filter((x) => x.id !== data.id);
      props.setAssociatedContact(remainingData);

      const uniqueValues = props.allContacts.filter((f) =>
        remainingData.every((u) => u.id !== f.id)
      );
      setUniqueValues(uniqueValues);
    }
    if (action === GLOBAL_TABLE_ACTIONS.CONTACT_DELETE) {
      props.setSelectedContactId(data.id);
      props.deleteContact({
        id: data.id,
        applyChanges: false,
      });
    }
    if (action === GLOBAL_TABLE_ACTIONS.EDIT) {
      props.getAssociatedLocations(data.id);
      props.getAssociatedServicePoints(data.id);
      props.getAssociatedServicePointGroups(data.id);
      setFormModel(data);
      setAddModal(true);
    }
  };

  const handleSubmit = () => {
    if (SelectedRows.length < 1) {
      customToast(t("please_select_contact"), toast.TYPE.ERROR);
      return;
    }

    let updatedValues = [];
    props.allContacts.forEach((x) => {
      if (SelectedRows.includes(x.id)) {
        updatedValues.push(x);
      }
    });

    updatedValues = [...updatedValues, ...props.contact];

    const uniqueValues = props.allContacts.filter((f) =>
      updatedValues.every((u) => u.id !== f.id)
    );

    setUniqueValues(uniqueValues);
    props.setAssociatedContact(updatedValues);

    toggle(false);
    resetModalData();
  };

  useEffect(() => {
    setValues([...props.contact]);
  }, [props.contact]);

  useEffect(() => {
    let uniqueValues = [];
    if (props.contact.length > 0) {
      uniqueValues = props.allContacts.filter((f) =>
        [...props.contact].every((u) => u.id !== f.id)
      );
      setUniqueValues(uniqueValues);
    } else {
      setUniqueValues(props.allContacts);
    }
    //eslint-disable-next-line
  }, [props.contact, props.allContacts]);

  //Used to close Form  Modal automatically on successfully submit.
  useEffect(() => {
    if (!props.isModalViewFormCloseValue) {
      addModalToggle();
      props.getAllContacts();
    }
    props.isModalViewFormClose(true);
    //eslint-disable-next-line
  }, [props.isModalViewFormCloseValue]);

  //Used to close Modal automatically on successfully submit.
  useEffect(() => {
    if (!props.isContactAssociatedValue) {
      setContactDeleteModal(!contactDeleteModal);
    }
    props.isContactAssociated(true);
    //eslint-disable-next-line
  }, [props.isContactAssociatedValue]);

  return (
    <Container>
      <Row>
        <Col>
          <div className="tab__height tabs__table">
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
                      <Button
                        disabled={props.model.disabled}
                        color="success"
                        onClick={() => {
                          addModalToggle(true);
                        }}
                      >
                        <i className="fa  fa-user-plus" />
                      </Button>
                    </Protect>
                  </ButtonGroup>
                </div>
              </div>

              <Protect
                itemType={SCREEN_ELEMENT_TYPES.TABLE}
                itemName="grid_Contact"
              >
                <ReactTableContactComponent
                  disabled={props.model.disabled}
                  getData={getColumnData}
                  columns={[...tableHeaders]}
                  data={[...values]}
                  tableConfiguration={gridConfiguration}
                  itemName="btn_deleteContact"
                />
              </Protect>
            </div>
            <DragableModal
              classHandle="second-handle"
              size="lg"
              toggle={toggle}
              modal={modal}
              headerTitle={t("contacts")}
            >
              <Container>
                <Row>
                  <Col>
                    <div className="form-height-without-tabs scrollable">
                      <ReactTableContactComponent
                        nestedModal
                        getData={getColumnData}
                        columns={[...tableHeaders]}
                        data={[...uniqueValues]}
                        tableConfiguration={multiSelectGridConfiguration}
                        setSelectedMachineRows={setSelectedRows}
                      />
                    </div>
                    <hr />
                    <Protect
                      itemType={SCREEN_ELEMENT_TYPES.BUTTON}
                      itemName="btn_submit"
                    >
                      <Button
                        type="submit"
                        className="submit-button"
                        color="success"
                        onClick={() => {
                          handleSubmit();
                        }}
                        disabled={props.model.disabled}
                      >
                        {t("submit")}
                      </Button>
                    </Protect>
                  </Col>
                </Row>
              </Container>
            </DragableModal>
          </div>
          <hr />
          <div className="tabs_spinner">
            <Button
              type="button"
              color="success"
              className="icon btn btn-prev btn-success btn-sm pull-left"
              onClick={props.previousTab}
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
                type="button"
                color="success"
                className="btn btn-submit btn-success btn-sm pull-right"
                disabled={props.model.disabled}
                onClick={() => props.onSubmit()}
              >
                {props.model.id ? t("update") : t("submit")}
              </Button>
            )}
          </div>
        </Col>
      </Row>
      <DragableModal
        classHandle="handle"
        size="lg"
        toggle={addModalToggle}
        modal={addModal}
        headerTitle={headerTitle(
          "contacts",
          formModel.name,
          formModel.id,
          formModel.disabled
        )}
      >
        <ContactFormModal
          {...props}
          formModel={formModel}
          toggle={addModalToggle}
        />
      </DragableModal>
      <DeleteAlertModal
        modal={contactDeleteModal}
        toggle={contactDeleteToggle}
        function={contactDeleteHandler}
        message={`This contact participates in ${props.associatedContactCount} notification rules. If it will be deleted, it will be removed from all notifications`}
      />
    </Container>
  );
};

// Mapping the component's props to the reducer's state
const mapStateToProps = (state) => ({
  spinnerActions: state.system.spinnerActions,
  contact: state.serviceGroups.contact,
  allContacts: state.contacts.allContacts,
  isModalViewFormCloseValue: state.system.isModalViewFormCloseValue,
  selectedContactId: state.contacts.selectedContactId,
  isContactAssociatedValue: state.contacts.isContactAssociatedValue,
  associatedContactCount: state.contacts.associatedContactCount,
});

// Mapping the component's props to the related actions
const mapDispatchToProps = (dispatch) => ({
  getAssociatedLocations: (id) =>
    dispatch(contactsActions.getAssociatedLocations(id)),
  getAssociatedServicePoints: (id) =>
    dispatch(contactsActions.getAssociatedServicePoints(id)),
  getAssociatedServicePointGroups: (id) =>
    dispatch(contactsActions.getAssociatedServicePointGroups(id)),
  getAllContacts: () => dispatch(contactsActions.getAllContacts()),
  deleteContact: (data) => dispatch(contactsActions.deleteContact(data)),

  setAssociatedLocations: (data) =>
    dispatch(contactsActions.setAssociatedLocations(data)),
  setAssociatedContact: (data) =>
    dispatch(serviceGroupsActions.setAssociatedContact(data)),
  setAssociatedServicePoints: (data) =>
    dispatch(contactsActions.setAssociatedServicePoints(data)),
  setAssociatedServicePointGroups: (data) =>
    dispatch(contactsActions.setAssociatedServicePointGroups(data)),
  isModalViewFormClose: (flag) =>
    dispatch(systemActions.isModalViewFormClose(flag)),
  isContactAssociated: (flag) =>
    dispatch(contactsActions.isContactAssociated(flag)),
  setSelectedContactId: (id) =>
    dispatch(contactsActions.setSelectedContactId(id)),
});

// mapping actions via props
export default connect(mapStateToProps, mapDispatchToProps)(ContactTab);
