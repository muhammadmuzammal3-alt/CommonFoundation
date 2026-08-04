import React, { useEffect, useState } from "react";
import { connect } from "react-redux";
import classnames123 from "classnames";
import { useTranslation } from "react-i18next";
import LoadingIcon from "mdi-react/LoadingIcon";
import Select from "react-select";
import {
  Row,
  Container,
  Col,
  Button,
  TabContent,
  TabPane,
  Nav,
  NavItem,
  NavLink,
} from "reactstrap";
import { AvForm, AvField } from "availity-reactstrap-validation";
import { holidayProfilesActions } from "../../Redux/Actions";
import { holidayProfilesConstants } from "../../Constants";
import { filterTypesConstant } from "../../Constants";
import { allSharedComponents } from "../../../../shared";
import {
  GENERIC_CRUD,
  SCREEN_ELEMENT_TYPES,
  GLOBAL_TABLE_ACTIONS,
  COUNTRIES,
} from "../../../../system";
import { customToast } from "../../../../shared/utility";
import { toast } from "react-toastify";
import {
  addInvalidationClass,
  checkOnBlurValidation,
  UTCToDateFormat,
  dateFormatToUTC,
} from "../../../../shared";
import ServicePointsTab from "./Tabs/ServicePointsTab";
import ServicePointsGroupsTab from "./Tabs/ServicePointsGroupsTab";
import PublicHolidays from "./Tabs/PublicHolidays";

//You can extract any shared component needed from here.
const {
  Protect,
  CustomCheckbox,
  FormInputWrapper,
  DragableModal,
  ReactTableWithoutPagination,
  DatePickerWrapper,
} = allSharedComponents;

const { COMPONENT_NAME } = holidayProfilesConstants;
const { CREATE, UPDATE } = GENERIC_CRUD;

const defaultForm = {
  name: "",
  date: null,
  stable: true,
};

let dummyId = 1;

let HolidayProfilesForm = (props) => {
  //Used for translation of key words.
  const { t } = useTranslation("common");

  const spinner = React.useCallback(
    (type) =>
      props.spinnerActions.findIndex((f) => f === COMPONENT_NAME + type),
    [props.spinnerActions]
  );

  const [allHolidays, setAllHolidays] = useState([]);
  const [selectedCountry, setSelectedCountry] = useState(null);

  const [activeTab, setActiveTab] = useState("generalTab");
  const [importDateModal, setImportDateModel] = useState(false);
  const dateModalToggle = () => {
    setImportDateModel(!importDateModal); //Used to toggle Import Date Modal.
  };

  const toggle = (tab) => {
    if (activeTab !== tab) setActiveTab(tab);
  };

  const [selectedOrganization, setSelectedOrganization] = useState(
    props.model.organization
  );

  const [holidayform, setHolidayForm] = useState({
    name: "",
    date: null,
    stable: true,
  });

  const [editId, setEditId] = useState(null);
  const [details, setDetails] = useState([]);
  const [isRequired, setIsRequired] = useState(false);

  const TableConfiguration = {
    actionColumn: true,
    edit: true,
    delete: true,
    view: false,
    checkboxColumn: false,
  };
  const headers = [
    {
      id: "name",
      Header: t("holiday_details_name"),
      accessor: "name",
      type: filterTypesConstant.TEXT,
    },
    {
      Header: t("holiday_details_date"),
      accessor: "date",
      type: filterTypesConstant.DATE,
    },
    {
      id: "stable",
      Header: t("holiday_details_stable"),
      accessor: "stable",
      type: filterTypesConstant.TEXT,
      Cell: (props) => {
        return props.cell.value ? t("yes") : t("no");
      },
    },
  ];

  const getColumnData = (data, action) => {
    if (action === GLOBAL_TABLE_ACTIONS.DELETE) {
      let newDetails = details.filter((x) => x.id !== data.id);
      setDetails(newDetails);
      setEditId(null);
      setHolidayForm(defaultForm);
    } else if (action === GLOBAL_TABLE_ACTIONS.EDIT) {
      setHolidayForm(defaultForm);
      let object = { ...data };
      let date = dateFormatToUTC(data.date);
      date = new Date(date * 1000);

      setEditId(data.id);
      setHolidayForm({ ...object, date: date });

      let x = document.getElementById("holidayDetails");
      x.scrollTop = 0;
    }
  };
  const holidaySubmit = (event, values, errors) => {
    if (holidayform.date === null) {
      return;
    }
    if (details.find((x) => x.date === values.date) && !editId) {
      customToast(t("holiday_present"), toast.TYPE.ERROR);
      return;
    }

    if (editId !== null) {
      let newDetails = [...details];
      for (var i in newDetails) {
        if (newDetails[i].id === editId) {
          let Date = dateFormatToUTC(holidayform.date);
          Date = UTCToDateFormat(Date);

          newDetails[i].name = holidayform.name;
          newDetails[i].date = Date;
          newDetails[i].stable = holidayform.stable;
          break; //Stop this loop, we found it!
        }
      }
      setDetails(newDetails);
      setEditId(null);
    } else {
      var arr = [];
      {
        let Date = dateFormatToUTC(holidayform.date);
        Date = UTCToDateFormat(Date);

        let object = {
          id: dummyId++,
          date: Date,
          name: holidayform.name,
          stable: holidayform.stable,
        };
        arr.push(object);
      }
      let newDetails = [...details, ...arr];
      setDetails(newDetails);
    }
    setHolidayForm(defaultForm);
  };

  const handleSubmit = (event, values, errors) => {
    if (selectedOrganization === null) {
      customToast(t("please_select_organization"), toast.TYPE.ERROR);
      return;
    }

    let newDetails = [];
    // eslint-disable-next-line
    details.map((detail) => {
      let UTCDate = dateFormatToUTC(detail.date);
      newDetails.push({
        ...detail,
        date: UTCDate,
      });
    });
    let object = {
      ...values,
      detail: newDetails,
      organizationId: selectedOrganization.id,
    };

    //update case
    if (props.model.id) {
      let updateObject = { ...object, id: props.model.id };
      props.updateItem(
        props.model.id,
        { ...props.model, ...updateObject },
        props.gridState
      );
    }
    //save case
    else {
      props.addItem({ ...object }, props.gridState);
    }
  };

  useEffect(() => {
    if (props.model.id) {
      props.getHolidayProfileDataById(props.model.id);
    }
    //eslint-disable-next-line
  }, []);

  useEffect(() => {
    let newDetails = [];
    // eslint-disable-next-line
    props.model.detail.map((detail) => {
      let Date = UTCToDateFormat(detail.date);
      let object = {
        id: dummyId++,
        date: Date,
        name: detail.name,
        stable: detail.stable,
      };
      newDetails.push(object);
    });
    setDetails(newDetails);
    //eslint-disable-next-line
  }, [props.model.detail]);

  useEffect(() => {
    if (selectedCountry) {
      const url =
        `${process.env.REACT_APP_CALENDAR_URL}/` +
        `en.${selectedCountry.name}%23` +
        `${process.env.REACT_APP_CALENDAR_ID}/events?key=` +
        `${process.env.REACT_APP_CALENDAR_API_KEY}`;

      fetch(url)
        .then((response) => response.json())
        .then((data) => {
          let holidays = [];
          // eslint-disable-next-line
          data.items.map((holiday) => {
            let currentYear = new Date();
            let holidayYear = new Date(holiday.start.date);
            if (
              currentYear.getFullYear() === holidayYear.getFullYear() &&
              holiday.description === "Public holiday"
            ) {
              let Date = dateFormatToUTC(holidayYear);
              Date = UTCToDateFormat(Date);
              holidays.push({ ...holiday, start: { date: Date } });
            }
          });
          setAllHolidays(holidays);
        });
    }
    //eslint-disable-next-line
  }, [selectedCountry]);

  return (
    <Container>
      <Row>
        <Col>
          <Nav tabs className="mb-2">
            <NavItem className="cursor_pointer">
              <NavLink
                className={classnames123({
                  active: activeTab === "generalTab",
                })}
                onClick={() => {
                  toggle("generalTab");
                }}
              >
                {t("general")}
              </NavLink>
            </NavItem>
            <NavItem className="cursor_pointer">
              <NavLink
                className={classnames123({
                  active: activeTab === "holidayDetailsTab",
                })}
                onClick={() => {
                  toggle("holidayDetailsTab");
                }}
              >
                {t("holiday_details")}
              </NavLink>
            </NavItem>
            <NavItem className="cursor_pointer">
              <NavLink
                className={classnames123({
                  active: activeTab === "servicePointsTab",
                })}
                onClick={() => {
                  toggle("servicePointsTab");
                }}
              >
                {t("service_points")}
              </NavLink>
            </NavItem>
            <NavItem className="cursor_pointer">
              <NavLink
                className={classnames123({
                  active: activeTab === "servicePointsGroupsTab",
                })}
                onClick={() => {
                  toggle("servicePointsGroupsTab");
                }}
              >
                {t("service_points_groups")}
              </NavLink>
            </NavItem>
          </Nav>
          <TabContent activeTab={activeTab}>
            <TabPane
              tabId="generalTab"
              className="form-height overflow-y hide-x"
            >
              <AvForm
                id="HolidayProfileForm"
                className="form"
                onValidSubmit={handleSubmit}
              >
                <div className="outer-div row">
                  <FormInputWrapper
                    isRequired
                    label="holiday_profiles_name"
                    itemType={SCREEN_ELEMENT_TYPES.FIELD}
                    itemName="field_name"
                  >
                    <AvField
                      type="text"
                      name="name"
                      value={props.model.name}
                      className="input-height"
                      disabled={props.model.disabled}
                      errorMessage={t("configurational_data_field")}
                      validate={{
                        required: {
                          value: true,
                        },
                        pattern: {
                          value: /^[^!@#$%^&*()_+\-=[\]{};':"\\|,.<>/?`~]+$/,
                        },
                        maxLength: {
                          value: 50,
                          errorMessage:
                            "Your name must be between 1 and 10 characters",
                        },
                      }}
                    />
                  </FormInputWrapper>
                  <FormInputWrapper
                    isRequired
                    label="organizations"
                    itemType={SCREEN_ELEMENT_TYPES.FIELD}
                    itemName="field_organizationId"
                  >
                    <Select
                      name="organizationId"
                      options={props.organizations.allOrganizations}
                      value={selectedOrganization}
                      onBlur={(e) =>
                        checkOnBlurValidation(e, selectedOrganization, 0)
                      }
                      onChange={(e) => {
                        setSelectedOrganization(e);
                      }}
                      maxMenuHeight={200}
                      getOptionLabel={(x) => x.name}
                      getOptionValue={(x) => x.id}
                      className="react-select z-index-1"
                      placeholder={t("select")}
                      classNamePrefix="react-select"
                      isDisabled={props.model.disabled}
                    />
                  </FormInputWrapper>
                  <FormInputWrapper
                    isRequired
                    label="holiday_profiles_description"
                    itemType={SCREEN_ELEMENT_TYPES.FIELD}
                    itemName="field_description"
                  >
                    <AvField
                      type="text"
                      name="description"
                      validate={{
                        required: {
                          value: true,
                          errorMessage: "Please enter a name",
                        },
                        maxLength: {
                          value: 50,
                          errorMessage:
                            "Your description must be between 1 and 10 characters",
                        },
                      }}
                      value={props.model.description}
                      className="input-height"
                      disabled={props.model.disabled}
                    />
                  </FormInputWrapper>
                  {!props.model.isActive ? (
                    <FormInputWrapper
                      label="is_active"
                      itemType={SCREEN_ELEMENT_TYPES.FIELD}
                      itemName="field_isActive"
                    >
                      <CustomCheckbox
                        className="custom-control custom-checkbox z-index"
                        name="isActive"
                        id="isActive"
                        disabled={props.model.disabled}
                        value={props.model.isActive}
                      />
                    </FormInputWrapper>
                  ) : (
                    ""
                  )}
                </div>
              </AvForm>
            </TabPane>
            <TabPane
              tabId="holidayDetailsTab"
              id="holidayDetails"
              className="form-height overflow-y"
            >
              <div className="outer-div">
                <AvForm className="form " onValidSubmit={holidaySubmit}>
                  <div className=" row holiday__details__from">
                    <div className=" col-md-6 col-sm-6 col-12">
                      <div className="form__form-group mb-0">
                        <span className="form__form-group-label">
                          {t("holiday_details_name")}
                        </span>
                        <span className="required-class"> *</span>
                        <div className="form__form-group-field">
                          <div className="form__form-group-input-wrap">
                            <AvField
                              required
                              type="text"
                              name="name"
                              className="input-height"
                              onChange={(event) => {
                                setHolidayForm({
                                  ...holidayform,
                                  name: event.target.value,
                                });
                              }}
                              value={holidayform.name}
                              disabled={props.model.disabled}
                            />
                          </div>
                        </div>
                      </div>
                    </div>

                    <div className=" col-md-6 col-sm-6 col-12">
                      <div className="form__form-group mb-0">
                        <span className="form__form-group-label">
                          {t("holiday_details_date")}
                        </span>
                        <span className="required-class"> *</span>
                        <div className="form__form-group-field">
                          <div className="form__form-group-input-wrap">
                            <DatePickerWrapper
                              selectedDate={holidayform.date}
                              setSelectedDate={(event) => {
                                setHolidayForm({
                                  ...holidayform,
                                  date: event,
                                });
                              }}
                              isRequired={isRequired}
                              disabled={props.model.disabled}
                            />
                          </div>
                        </div>
                      </div>
                    </div>

                    <div className="col-md-6 col-sm-6 col-12 d-flex align-items-center">
                      <label
                        className="toggle-btn ml-0 mb-2"
                        htmlFor="stable_toggle"
                      >
                        <span className="toggle__label mr-0">
                          {t("holiday_details_stable")}
                        </span>
                        <input
                          className="toggle-btn__input"
                          type="checkbox"
                          name="stable_toggle"
                          id="stable_toggle"
                          checked={holidayform.stable}
                          onChange={(event) => {
                            setHolidayForm({
                              ...holidayform,
                              stable: !holidayform.stable,
                            });
                          }}
                          disabled={props.model.disabled}
                        />
                        <span className="toggle-btn__input-label switch__button ml-3 mr-3" />
                      </label>
                    </div>

                    <div className=" col-md-6 col-sm-6 col-12">
                      <div className="form__form-group mb-0 pr-0">
                        <div className="form__form-group-field">
                          <div className="form__form-group-input-wrap">
                            <Button
                              disabled={props.model.disabled}
                              type="submit"
                              className="add-button-setting"
                              color="success"
                              size="sm"
                              onClick={() => {
                                if (holidayform.date === null)
                                  setIsRequired(true);
                              }}
                            >
                              {editId ? t("update") : t("insert")}
                            </Button>
                            <Button
                              disabled={props.model.disabled}
                              type="button"
                              className="add-button-setting"
                              color="success"
                              size="sm"
                              onClick={() => {
                                setEditId(null);
                                setHolidayForm(defaultForm);
                              }}
                            >
                              {t("cancel")}
                            </Button>
                            <Button
                              disabled={props.model.disabled}
                              type="button"
                              className="add-button-setting"
                              color="primary"
                              size="sm"
                              onClick={dateModalToggle}
                            >
                              {t("import")}
                            </Button>
                          </div>
                        </div>
                      </div>
                    </div>
                    <hr />
                  </div>
                </AvForm>
                <Protect
                  itemType={SCREEN_ELEMENT_TYPES.TABLE}
                  itemName="grid_detail"
                >
                  <ReactTableWithoutPagination
                    disabled={props.model.disabled}
                    getData={getColumnData}
                    columns={headers}
                    data={details}
                    tableConfiguration={TableConfiguration}
                    itemName="holidayProfileDetail_delete"
                  />
                </Protect>
              </div>
            </TabPane>
            <TabPane tabId="servicePointsTab">
              <div className="form-height scrollable">
                <ServicePointsTab {...props} />
              </div>
            </TabPane>
            <TabPane tabId="servicePointsGroupsTab">
              <div className="form-height scrollable">
                <ServicePointsGroupsTab {...props} />
              </div>
            </TabPane>
            <hr />
            {spinner(CREATE + UPDATE) > -1 ? (
              <div className="text-center">
                <div className="spinner">
                  <LoadingIcon />
                </div>
              </div>
            ) : (
              <Protect
                itemType={SCREEN_ELEMENT_TYPES.BUTTON}
                itemName="btn_submit"
              >
                <Button
                  type="submit"
                  color="success"
                  form="HolidayProfileForm"
                  className="submit-button"
                  disabled={props.model.disabled}
                  onClick={() => addInvalidationClass(selectedOrganization)}
                >
                  {props.model.id ? t("update") : t("submit")}
                </Button>
              </Protect>
            )}
          </TabContent>
        </Col>
      </Row>
      <DragableModal
        classHandle="second-handle"
        size="lg"
        toggle={dateModalToggle}
        modal={importDateModal}
        headerTitle={t("public_holiday")}
      >
        <PublicHolidays
          gridData={details}
          gridAllData={allHolidays}
          setGridData={setDetails}
          toggle={dateModalToggle}
          country={COUNTRIES}
          selectedCountry={selectedCountry}
          setSelectedCountry={setSelectedCountry}
        />
      </DragableModal>
    </Container>
  );
};

const mapStateToProps = (state) => {
  return {
    spinnerActions: state.system.spinnerActions,
    organizations: state.organization,
  };
};

// Mapping the component's props to the related actions
const mapDispatchToProps = (dispatch) => {
  return {
    addItem: (data, gridState) =>
      dispatch(holidayProfilesActions.addItem(data, gridState)),
    updateItem: (id, data, gridState) =>
      dispatch(holidayProfilesActions.updateItem(id, data, gridState)),
    getHolidayProfileDataById: (id) =>
      dispatch(holidayProfilesActions.getHolidayProfileDataById(id)),
  };
};

//mapping actions via props
export default connect(
  mapStateToProps,
  mapDispatchToProps
)(HolidayProfilesForm);
